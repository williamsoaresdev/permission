import { Component, OnInit, signal, inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, ActivatedRoute } from '@angular/router';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { PermissionService } from '../../../core/services/permission.service';
import { PermissionTypeService } from '../../../core/services/permission-type.service';
import { PermissionType } from '../../../core/models';

@Component({
  selector: 'app-permission-form',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatCardModule,
    MatDatepickerModule,
    MatNativeDateModule
  ],
  templateUrl: './permission-form.component.html',
  styleUrl: './permission-form.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PermissionFormComponent implements OnInit {
  private readonly permissionService = inject(PermissionService);
  private readonly permissionTypeService = inject(PermissionTypeService);
  private readonly fb = inject(FormBuilder);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  protected readonly permissionTypes = signal<PermissionType[]>([]);
  protected readonly isEditMode = signal(false);
  protected readonly loading = signal(false);

  protected readonly form: FormGroup = this.fb.group({
    id: [0],
    nombreEmpleado: ['', [Validators.required, Validators.minLength(3)]],
    apellidoEmpleado: ['', [Validators.required, Validators.minLength(3)]],
    tipoPermiso: [null, Validators.required],
    fechaPermiso: [new Date(), Validators.required]
  });

  ngOnInit(): void {
    this.loadPermissionTypes();
    
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode.set(true);
      this.loadPermission(+id);
    }
  }

  loadPermissionTypes(): void {
    this.permissionTypeService.getAll().subscribe({
      next: (data) => this.permissionTypes.set(data)
    });
  }

  loadPermission(id: number): void {
    this.loading.set(true);
    this.permissionService.getById(id).subscribe({
      next: (permission) => {
        this.form.patchValue({
          id: permission.id,
          nombreEmpleado: permission.nombreEmpleado,
          apellidoEmpleado: permission.apellidoEmpleado,
          tipoPermiso: permission.tipoPermiso,
          fechaPermiso: new Date(permission.fechaPermiso)
        });
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  onSubmit(): void {
    if (this.form.invalid) {
      return;
    }

    this.loading.set(true);
    const formValue = this.form.value;
    const request = {
      ...formValue,
      fechaPermiso: new Date(formValue.fechaPermiso).toISOString()
    };

    if (this.isEditMode()) {
      this.permissionService.update(request).subscribe({
        next: () => {
          this.loading.set(false);
          this.router.navigate(['/permissions']);
        },
        error: () => this.loading.set(false)
      });
    } else {
      this.permissionService.create(request).subscribe({
        next: () => {
          this.loading.set(false);
          this.router.navigate(['/permissions']);
        },
        error: () => this.loading.set(false)
      });
    }
  }

  onCancel(): void {
    this.router.navigate(['/permissions']);
  }
}
