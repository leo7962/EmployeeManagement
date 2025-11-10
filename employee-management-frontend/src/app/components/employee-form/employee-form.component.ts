import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { UpdateEmployee, CreateEmployee } from '../../models/employee';
import { EmployeeService } from '../../services/EmployeeService';

@Component({
  selector: 'app-employee-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './employee-form.component.html',
  styleUrl: './employee-form.component.scss',
})
export class EmployeeFormComponent implements OnInit {
  employeeForm: FormGroup;
  isEditMode: boolean = false;
  isSubmitting: boolean = false;
  error: string = '';
  employeeId: string | null = null;

  departments = [
    { value: 'IT', label: 'Technology (IT)' },
    { value: 'HumanResources', label: 'Human Resources' },
    { value: 'Finance', label: 'Finance' },
    { value: 'Marketing', label: 'Marketing' },
    { value: 'Sales', label: 'Sales' },
    { value: 'Operations', label: 'Operations' },
    { value: 'ResearchAndDevelopment', label: 'Research & Development' },
  ];

  constructor(
    private fb: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private employeeService: EmployeeService
  ) {
    this.employeeForm = this.createForm();
  }

  ngOnInit(): void {
    this.employeeId = this.route.snapshot.paramMap.get('id');
    this.isEditMode = !!this.employeeId;

    if (this.isEditMode) {
      this.loadEmployeeForEdit();
    }
  }

  createForm(): FormGroup {
    return this.fb.group({
      fullName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
      hireDate: ['', [Validators.required]],
      position: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(50)]],
      salary: ['', [Validators.required, Validators.min(0), Validators.max(1000000)]],
      department: ['', [Validators.required]],
    });
  }

  loadEmployeeForEdit(): void {
    if (!this.employeeId) return;

    this.employeeService.getEmployeeById(this.employeeId).subscribe({
      next: (employee) => {
        // Formatear la fecha para el input date
        const hireDate = new Date(employee.hireDate).toISOString().split('T')[0];

        this.employeeForm.patchValue({
          fullName: employee.fullName,
          hireDate: hireDate,
          position: employee.position,
          salary: employee.salary,
          department: employee.department,
        });
      },
      error: (error) => {
        this.error = 'Error loading employee data. Please try again.';
        console.error('Error loading employee:', error);
      },
    });
  }

  onSubmit(): void {
    if (this.employeeForm.invalid) {
      this.markFormGroupTouched();
      return;
    }

    this.isSubmitting = true;
    this.error = '';

    const formValue = this.employeeForm.value;

    if (this.isEditMode && this.employeeId) {
      const updateData: UpdateEmployee = {
        fullName: formValue.fullName,
        position: formValue.position,
        salary: formValue.salary,
        department: formValue.department,
      };

      this.employeeService.updateEmployee(this.employeeId, updateData).subscribe({
        next: () => {
          this.router.navigate(['/employees', this.employeeId]);
        },
        error: (error) => {
          this.handleError(error, 'updating');
        },
      });
    } else {
      const createData: CreateEmployee = {
        fullName: formValue.fullName,
        hireDate: formValue.hireDate,
        position: formValue.position,
        salary: formValue.salary,
        department: formValue.department,
      };

      this.employeeService.createEmployee(createData).subscribe({
        next: (id) => {
          this.router.navigate(['/employees', id]);
        },
        error: (error) => {
          this.handleError(error, 'creating');
        },
      });
    }
  }

  private handleError(error: any, action: string): void {
    this.isSubmitting = false;
    this.error = `Error ${action} employee. Please try again.`;
    console.error(`Error ${action} employee:`, error);

    if (error.error && typeof error.error === 'string') {
      this.error = error.error;
    }
  }

  markFormGroupTouched(): void {
    Object.keys(this.employeeForm.controls).forEach((key) => {
      const control = this.employeeForm.get(key);
      control?.markAsTouched();
    });
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.employeeForm.get(fieldName);
    return !!(field && field.invalid && (field.touched || field.dirty));
  }

  getFieldError(fieldName: string): string {
    const field = this.employeeForm.get(fieldName);
    if (field?.errors) {
      if (field.errors['required']) return 'This field is required';
      if (field.errors['minlength'])
        return `Minimum length is ${field.errors['minlength'].requiredLength} characters`;
      if (field.errors['maxlength'])
        return `Maximum length is ${field.errors['maxlength'].requiredLength} characters`;
      if (field.errors['min']) return `Minimum value is ${field.errors['min'].min}`;
      if (field.errors['max']) return `Maximum value is ${field.errors['max'].max}`;
    }
    return '';
  }

  get todayDate(): string {
    return new Date().toISOString().split('T')[0];
  }

  get title(): string {
    return this.isEditMode ? 'Edit Employee' : 'Add New Employee';
  }

  get submitButtonText(): string {
    return this.isSubmitting
      ? this.isEditMode
        ? 'Updating...'
        : 'Creating...'
      : this.isEditMode
      ? 'Update Employee'
      : 'Create Employee';
  }
}
