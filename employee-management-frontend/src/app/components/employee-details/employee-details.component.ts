import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { Employee } from '../../models/employee';
import { EmployeeService } from '../../services/EmployeeService';

@Component({
  selector: 'app-employee-details',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './employee-details.component.html',
  styleUrl: './employee-details.component.scss',
})
export class EmployeeDetailsComponent implements OnInit {
  employee: Employee | null = null;
  isLoading: boolean = false;
  error: string = '';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private employeeService: EmployeeService
  ) { }

  ngOnInit(): void {
    this.loadEmployee();
  }

  loadEmployee(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      this.error = 'Employee ID not provided';
      return;
    }

    this.isLoading = true;
    this.error = '';

    this.employeeService.getEmployeeById(id).subscribe({
      next: (data) => {
        this.employee = data;
        this.isLoading = false;
      },
      error: (error) => {
        this.error = 'Error loading employee details. Please try again.';
        this.isLoading = false;
        console.error('Error loading employee:', error);
      }
    });
  }

  deleteEmployee(): void {
    if (!this.employee) return;

    if (confirm(`Are you sure you want to delete ${this.employee.fullName}?`)) {
      this.employeeService.deleteEmployee(this.employee.id).subscribe({
        next: () => {
          this.router.navigate(['/employees']);
        },
        error: (error) => {
          this.error = 'Error deleting employee. Please try again.';
          console.error('Error deleting employee:', error);
        }
      });
    }
  }

  getDepartmentBadgeClass(department: string): string {
    const departmentClasses: { [key: string]: string } = {
      'IT': 'badge bg-primary',
      'HumanResources': 'badge bg-success',
      'Finance': 'badge bg-info',
      'Marketing': 'badge bg-warning',
      'Sales': 'badge bg-danger',
      'Operations': 'badge bg-secondary',
      'ResearchAndDevelopment': 'badge bg-dark'
    };
    return departmentClasses[department] || 'badge bg-light text-dark';
  }

  formatDate(dateString: string): string {
    return new Date(dateString).toLocaleDateString('es-ES', {
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
  }

  formatCurrency(amount: number): string {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD'
    }).format(amount);
  }

  calculateTenure(hireDate: string): string {
    const hire = new Date(hireDate);
    const now = new Date();
    
    const years = now.getFullYear() - hire.getFullYear();
    const months = now.getMonth() - hire.getMonth();
    
    let tenure = '';
    if (years > 0) {
      tenure += `${years} year${years > 1 ? 's' : ''}`;
    }
    if (months > 0) {
      if (tenure) tenure += ', ';
      tenure += `${months} month${months > 1 ? 's' : ''}`;
    }
    
    return tenure || 'Less than a month';
  }
}
