export interface Employee {
  id: string;
  fullName: string;
  hireDate: string;
  position: string;
  salary: number;
  department: string;
  formattedSalary?: string;
  formattedHireDate?: string;
}

export interface CreateEmployee {
  fullName: string;
  hireDate: string;
  position: string;
  salary: number;
  department: string;
}

export interface UpdateEmployee {
  fullName: string;
  position: string;
  salary: number;
  department: string;
}
