import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { PermissionType, CreatePermissionTypeRequest, UpdatePermissionTypeRequest } from '../models';

@Injectable({
  providedIn: 'root'
})
export class PermissionTypeService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/permission-types';

  getAll(): Observable<PermissionType[]> {
    return this.http.get<PermissionType[]>(this.baseUrl);
  }

  getById(id: number): Observable<PermissionType> {
    return this.http.get<PermissionType>(`${this.baseUrl}/${id}`);
  }

  create(request: CreatePermissionTypeRequest): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.baseUrl, request);
  }

  update(id: number, request: UpdatePermissionTypeRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
