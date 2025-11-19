import { Component, inject, signal, Inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { PermissionTypeService } from '../../../core/services/permission-type.service';
import { PermissionType } from '../../../core/models';

@Component({
  selector: 'app-permission-type-dialog',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule
  ],
  template: `
    <h2 mat-dialog-title>{{ data ? 'Editar Tipo de Permissão' : 'Novo Tipo de Permissão' }}</h2>
    <mat-dialog-content>
      <form [formGroup]="form">
        <mat-form-field appearance="outline" class="full-width">
          <mat-label>Descrição</mat-label>
          <input matInput formControlName="descripcion" required>
          @if (form.get('descripcion')?.hasError('required') && form.get('descripcion')?.touched) {
            <mat-error>Descrição é obrigatória</mat-error>
          }
          @if (form.get('descripcion')?.hasError('minlength')) {
            <mat-error>Descrição deve ter no mínimo 3 caracteres</mat-error>
          }
        </mat-form-field>
      </form>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button (click)="onCancel()">Cancelar</button>
      <button mat-raised-button color="primary" (click)="onSubmit()" [disabled]="form.invalid || loading()">
        {{ data ? 'Atualizar' : 'Criar' }}
      </button>
    </mat-dialog-actions>
  `,
  styles: [`
    .full-width {
      width: 100%;
    }

    mat-dialog-content {
      min-width: 400px;
      padding: 1rem 0;
    }
  `],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PermissionTypeDialogComponent {
  private readonly permissionTypeService = inject(PermissionTypeService);
  private readonly fb = inject(FormBuilder);
  private readonly dialogRef = inject(MatDialogRef<PermissionTypeDialogComponent>);

  protected readonly loading = signal(false);
  protected readonly form: FormGroup;

  constructor(@Inject(MAT_DIALOG_DATA) public data: PermissionType | null) {
    this.form = this.fb.group({
      descripcion: [this.data?.descripcion || '', [Validators.required, Validators.minLength(3)]]
    });
  }

  onSubmit(): void {
    if (this.form.invalid) {
      return;
    }

    this.loading.set(true);
    const descripcion = this.form.value.descripcion;

    if (this.data) {
      const request = { id: this.data.id, descripcion };
      this.permissionTypeService.update(this.data.id, request).subscribe({
        next: () => {
          this.loading.set(false);
          this.dialogRef.close(true);
        },
        error: () => this.loading.set(false)
      });
    } else {
      this.permissionTypeService.create({ descripcion }).subscribe({
        next: () => {
          this.loading.set(false);
          this.dialogRef.close(true);
        },
        error: () => this.loading.set(false)
      });
    }
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}
