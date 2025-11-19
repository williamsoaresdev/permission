import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Permission, CreatePermissionRequest, UpdatePermissionRequest } from '../models';

@Injectable({
  providedIn: 'root'
})
export class PermissionService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/permissions';

  getAll(): Observable<Permission[]> {
    return this.http.get<Permission[]>(this.baseUrl);
  }

  getById(id: number): Observable<Permission> {
    return this.http.get<Permission>(`${this.baseUrl}/${id}`);
  }

  create(request: CreatePermissionRequest): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(`${this.baseUrl}/request`, request);
  }

  update(request: UpdatePermissionRequest): Observable<boolean> {
    return this.http.put<boolean>(`${this.baseUrl}/modify`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
