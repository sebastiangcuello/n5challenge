import api from './api';
import type { Permission, CreatePermissionDto, UpdatePermissionDto } from '../types/permission';

export const getPermissions = async (): Promise<Permission[]> => {
    const response = await api.get<Permission[]>('/permissions');
    return response.data;
};

export const requestPermission = async (permission: CreatePermissionDto): Promise<Permission> => {
    const response = await api.post<Permission>('/permissions', permission);
    return response.data;
};

export const updatePermission = async (id: number, permission: UpdatePermissionDto): Promise<Permission> => {
    const response = await api.put<Permission>(`/permissions/${id}`, permission);
    return response.data;
};
