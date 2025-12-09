export interface PermissionType {
    id: number;
    descripcion: string;
}

export interface Permission {
    id: number;
    nombreEmpleado: string;
    apellidoEmpleado: string;
    tipoPermiso: number;
    fechaPermiso: string;
    permissionType?: PermissionType;
}

export interface CreatePermissionDto {
    nombreEmpleado: string;
    apellidoEmpleado: string;
    tipoPermiso: number;
    fechaPermiso: string;
}

export interface UpdatePermissionDto {
    id: number;
    nombreEmpleado: string;
    apellidoEmpleado: string;
    tipoPermiso: number;
    fechaPermiso: string;
}
