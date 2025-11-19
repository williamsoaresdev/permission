export interface Permission {
  id: number;
  nombreEmpleado: string;
  apellidoEmpleado: string;
  tipoPermiso: number;
  tipoPermisoDescripcion: string;
  fechaPermiso: string;
}

export interface CreatePermissionRequest {
  nombreEmpleado: string;
  apellidoEmpleado: string;
  tipoPermiso: number;
  fechaPermiso: string;
}

export interface UpdatePermissionRequest {
  id: number;
  nombreEmpleado: string;
  apellidoEmpleado: string;
  tipoPermiso: number;
  fechaPermiso: string;
}
