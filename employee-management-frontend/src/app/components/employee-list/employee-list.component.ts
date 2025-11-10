import { Component, OnInit } from '@angular/core';
import { Employee } from '../../models/employee';
import { EmployeeService } from '../../services/EmployeeService';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-employee-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './employee-list.component.html',
  styleUrl: './employee-list.component.scss',
})
export class EmployeeListComponent implements OnInit {
  employees: Employee[] = [];
  filteredEmployees: Employee[] = [];
  searchTerm: string = '';
  isLoading: boolean = false;
  error: string = '';

  constructor(private employeeService: EmployeeService) { }

  ngOnInit(): void {
    this.loadEmployees();
  }

  loadEmployees(): void {
    this.isLoading = true;
    this.error = '';

    this.employeeService.getEmployees(this.searchTerm).subscribe({
      next: (data) => {
        this.employees = data;
        this.filteredEmployees = data;
        this.isLoading = false;
      },
      error: (error) => {
        this.error = 'Error loading employees. Please try again.';
        this.isLoading = false;
        console.error('Error loading employees:', error);
      }
    });
  }

  onSearch(): void {
    this.loadEmployees();
  }

  clearSearch(): void {
    this.searchTerm = '';
    this.loadEmployees();
  }

  deleteEmployee(id: string): void {
    if (confirm('Are you sure you want to delete this employee?')) {
      this.employeeService.deleteEmployee(id).subscribe({
        next: () => {
          // Remove from both arrays
          this.employees = this.employees.filter(e => e.id !== id);
          this.filteredEmployees = this.filteredEmployees.filter(e => e.id !== id);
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
    return new Date(dateString).toLocaleDateString('es-ES');
  }

  formatCurrency(amount: number): string {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD'
    }).format(amount);
  }
}
