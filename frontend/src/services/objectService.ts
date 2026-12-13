import { api } from "./api-client";

interface PropertyDto {
  name: string;
  value: string;
}

interface ObjectDto {
    id: string;
    textContent: string | null;
    properties: PropertyDto[];
}

export const getCurrentWorkspace = () =>
  api.get<{ id: string }>("/workspaces/current");

export const getObjectTypes = (workspaceId: string) =>
  api.get<unknown[]>(`/workspaces/${workspaceId}/object-types`);

export const getObjectsByType = (objectTypeId: string) =>
  api.get<ObjectDto[]>(`/object-types/${objectTypeId}/objects`);

export const getObject = (id: string) =>
  api.get<ObjectDto>(`/objects/${id}`);

export const createObject = (objectTypeId: string) =>
    api.post<ObjectDto>(`/object-types/${objectTypeId}/objects`, {});

export const patchObject = (objectId: string, objectData: Partial<ObjectDto>) =>
    api.patch<ObjectDto>(`/objects/${objectId}`, objectData);

export const deleteObject = (objectId: string) =>
    api.delete(`/objects/${objectId}`);
