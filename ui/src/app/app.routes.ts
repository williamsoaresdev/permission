import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', redirectTo: '/permissions', pathMatch: 'full' },
  {
    path: 'permissions',
    loadComponent: () => import('./features/permissions/permission-list/permission-list.component').then(m => m.PermissionListComponent)
  },
  {
    path: 'permissions/new',
    loadComponent: () => import('./features/permissions/permission-form/permission-form.component').then(m => m.PermissionFormComponent)
  },
  {
    path: 'permissions/edit/:id',
    loadComponent: () => import('./features/permissions/permission-form/permission-form.component').then(m => m.PermissionFormComponent)
  },
  {
    path: 'permission-types',
    loadComponent: () => import('./features/permission-types/permission-type-list/permission-type-list.component').then(m => m.PermissionTypeListComponent)
  }
];
