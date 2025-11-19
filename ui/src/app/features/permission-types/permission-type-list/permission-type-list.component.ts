import { Component, OnInit, signal, inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatDialog } from '@angular/material/dialog';
import { PermissionTypeService } from '../../../core/services/permission-type.service';
import { PermissionType } from '../../../core/models';
import { PermissionTypeDialogComponent } from '../permission-type-dialog/permission-type-dialog.component';

@Component({
  selector: 'app-permission-type-list',
  imports: [
    CommonModule,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatProgressSpinnerModule,
    MatTooltipModule
  ],
  templateUrl: './permission-type-list.component.html',
  styleUrl: './permission-type-list.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PermissionTypeListComponent implements OnInit {
  private readonly permissionTypeService = inject(PermissionTypeService);
  private readonly dialog = inject(MatDialog);

  protected readonly permissionTypes = signal<PermissionType[]>([]);
  protected readonly loading = signal(false);
  protected readonly displayedColumns = ['id', 'descripcion', 'actions'];

  ngOnInit(): void {
    this.loadPermissionTypes();
  }

  loadPermissionTypes(): void {
    this.loading.set(true);
    this.permissionTypeService.getAll().subscribe({
      next: (data) => {
        this.permissionTypes.set(data);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  openDialog(permissionType?: PermissionType): void {
    const dialogRef = this.dialog.open(PermissionTypeDialogComponent, {
      width: '500px',
      data: permissionType
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.loadPermissionTypes();
      }
    });
  }

  deletePermissionType(id: number): void {
    if (confirm('Deseja realmente excluir este tipo de permissão?')) {
      this.loading.set(true);
      this.permissionTypeService.delete(id).subscribe({
        next: () => this.loadPermissionTypes(),
        error: () => this.loading.set(false)
      });
    }
  }
}
