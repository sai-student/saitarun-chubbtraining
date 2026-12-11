import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-employee',
  styleUrl: './employee.css',
  templateUrl: './employee.html',
})
// export class Employee {
//   employeeId=101;
//   employeeName='rahul sharma';
//   designation='software architect';
//   salary=85000;
//   department='it';
// }
// export class Employee{
//   isDisabled=true;
//   website="https:angular.dev";
// }
// 
export class Employee{
  employeeId=101;
  employeeName='Rahul Sharma';
  designation='Software Architect';
  experience=18;
  salary=85000;
  department='IT';
  updateEmployeeDetails(){
    console.log('Employee details updated successfully')
  }
}
