import { Component, OnInit, signal, inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatSnackBar } from '@angular/material/snack-bar';
import { PermissionService } from '../../../core/services/permission.service';
import { Permission } from '../../../core/models';

@Component({
  selector: 'app-permission-list',
  imports: [
    CommonModule,
    RouterLink,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatProgressSpinnerModule,
    MatTooltipModule
  ],
  templateUrl: './permission-list.component.html',
  styleUrl: './permission-list.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PermissionListComponent implements OnInit {
  private readonly permissionService = inject(PermissionService);
  private readonly snackBar = inject(MatSnackBar);

  protected readonly permissions = signal<Permission[]>([]);
  protected readonly loading = signal(false);
  protected readonly displayedColumns = ['id', 'nombreEmpleado', 'apellidoEmpleado', 'tipoPermisoDescripcion', 'fechaPermiso', 'actions'];

  ngOnInit(): void {
    this.loadPermissions();
  }

  loadPermissions(): void {
    this.loading.set(true);
    this.permissionService.getAll().subscribe({
      next: (data) => {
        this.permissions.set(data);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  deletePermission(id: number): void {
    if (!confirm('Deseja realmente excluir esta permissão?')) return;

    this.permissionService.delete(id).subscribe({
      next: () => {
        this.snackBar.open('Permissão excluída com sucesso', 'Fechar', { duration: 3000 });
        this.loadPermissions();
      },
      error: () => {
        this.snackBar.open('Erro ao excluir permissão', 'Fechar', { duration: 3000 });
      }
    });
  }
}
