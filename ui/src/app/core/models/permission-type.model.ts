export interface PermissionType {
  id: number;
  descripcion: string;
}

export interface CreatePermissionTypeRequest {
  descripcion: string;
}

export interface UpdatePermissionTypeRequest {
  id: number;
  descripcion: string;
}
