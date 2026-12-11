// import { Component, inject } from '@angular/core';
// import { Employee } from './employee';

// @Component({
//   selector: 'app-root',
//   imports: [],
//   templateUrl: './app.html',
//   styleUrl: './app.css'
// })
// export class App {

//   employeeService = inject(Employee); //new Employee(); // dependency injection

//   employees = this.employeeService.getEmployees(); //Null Ref Exception

// }


// // Employee employeeService -- Reference to the Employee class, but it is not initialized.
// // Employee employeeService = new Employee(); You have tightly coupled -- This line is commented out, so the employeeService is not being instantiated, leading to a null reference exception when trying to call getEmployees() on it.

import { Component, inject } from '@angular/core';
import { CalcService } from './calculator';

@Component({
  selector: 'app-root',
  templateUrl: './app.html'
})
export class App {

  calc = inject(CalcService);

  result: number = 0;

  add() {
    this.result = this.calc.add(3, 4);
  }

  sub() {
    this.result = this.calc.sub(3, 4);
  }

  mul() {
    this.result = this.calc.mul(3, 4);
  }

  div() {
    this.result = this.calc.div(3, 4);
  }
}