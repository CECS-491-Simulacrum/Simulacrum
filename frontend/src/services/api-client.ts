// Uses VITE_API_URL from .env if set, otherwise "/api"
const API_URL: string = import.meta.env?.VITE_API_URL ?? "/api";

type Method = "GET" | "POST" | "PUT" | "PATCH" | "DELETE";

export interface RequestOptions {
  params?: Record<string, string | number | undefined>;
  headers?: Record<string, string>;
  signal?: AbortSignal;
}

export class ApiError extends Error {
  status: number;
  data: unknown;
  

  constructor(message: string, status: number, data: unknown) {
    super(message);
    this.name = "ApiError";
    this.status = status; // e.g. 404
    this.data = data;     // whatever the server sent back
  }
}

// <T> is the shape of the data you expect back
async function request<T>(
  method: Method,
  path: string,
  { body, params, headers, signal }: RequestOptions & { body?: unknown } = {},
): Promise<T> {
  // { page: 1 } becomes "?page=1"; undefined values are skipped
  const query = new URLSearchParams(
    Object.entries(params ?? {})
      .filter(([, value]) => value !== undefined)
      .map(([key, value]) => [key, String(value)]),
  ).toString();
  const url = `${API_URL}${path}${query ? `?${query}` : ""}`;

  const response = await fetch(url, {
    method,
    credentials: "include", // send cookies, for login sessions
    headers: {
      Accept: "application/json",
      ...(body !== undefined && { "Content-Type": "application/json" }),
      ...headers,
    },
    body: body !== undefined ? JSON.stringify(body) : undefined,
    signal,
  });

  // Some responses are empty (204) or not JSON (an HTML error page)
  const text = await response.text();
  let data: any = null;
  try {
    data = text ? JSON.parse(text) : null;
  } catch {
    data = text;
  }

  // fetch does NOT throw on 404 or 500, so we have to
  if (!response.ok) {
    const message = data?.message ?? `Request failed (${response.status})`;
    throw new ApiError(message, response.status, data);
  }
  return data as T;
}

// The single shared instance: every file that imports `api` gets this object
export const api = {
  get: <T>(path: string, options?: RequestOptions) =>
    request<T>("GET", path, options),
  post: <T>(path: string, body: unknown, options?: RequestOptions) =>
    request<T>("POST", path, { ...options, body }),
  put: <T>(path: string, body: unknown, options?: RequestOptions) =>
    request<T>("PUT", path, { ...options, body }),
  patch: <T>(path: string, body: unknown, options?: RequestOptions) =>
    request<T>("PATCH", path, { ...options, body }),
  delete: <T>(path: string, options?: RequestOptions) =>
    request<T>("DELETE", path, options),
};