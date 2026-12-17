import { api } from "./api-client";
import type { components } from '../types/api';

export type ObjectDto = components["schemas"]["ObjectDto"];
export type ObjectTypeDto = components["schemas"]["ObjectTypeDto"];
export type WorkspaceDto = components["schemas"]["WorkspaceDto"];
export type UpdateObjectDto = components["schemas"]["UpdateObjectDto"];

// PropertyValueDto and its operations are next to be imported 

export const getCurrentWorkspace = () =>
  api.get<WorkspaceDto>("/workspaces/current");

export const getObjectTypes = (workspaceId: string) =>
  api.get<ObjectTypeDto[]>(`/workspaces/${workspaceId}/object-types`);

export const getObjectsByType = (objectTypeId: string) =>
  api.get<ObjectDto[]>(`/object-types/${objectTypeId}/objects`);

export const getObject = (id: string) =>
  api.get<ObjectDto>(`/objects/${id}`);

// Contract allows optional ID, this needs to be fixed.
// enforce a string temporarily to prevent errors 
export const createObject = (objectTypeId: string) =>
    api.post<ObjectDto>(`/objects`, {"objectTypeId": objectTypeId});

export const patchObject = (objectId: string, objectData: UpdateObjectDto) =>
    api.patch<ObjectDto>(`/objects/${objectId}`, objectData);

export const deleteObject = (objectId: string) =>
    api.delete(`/objects/${objectId}`);
