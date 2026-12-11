// import { Component } from '@angular/core';
// import { DecimalPipe } from '@angular/common';
// import { Employee } from './employee/employee';

// @Component({
//   selector: 'app-root',
//   imports: [Employee, DecimalPipe],
//   templateUrl: './app.html',
//   styleUrl: './app.css'
// })
// export class App {

//   studentName = 'Arjun Kumar';

//   marks = {
//     mathematics: 75,
//     science: 80,
//     english: 85
//   };

//   get totalMarks() {
//     return this.marks.mathematics +
//            this.marks.science +
//            this.marks.english;
//   }

//   get percentage() {
//     return (this.totalMarks / 300) * 100;
//   }

//   get result() {
//     return this.percentage >= 35 ? 'PASS' : 'FAIL';
//   }

//   updateMarks(newMarks: any) {
//     this.marks = newMarks;
//   }
// }


// import { Component } from '@angular/core';
// import { EmployeeList } from './employee-list/employee-list';

// @Component({
//   selector: 'app-root',
//   imports: [EmployeeList],
//   templateUrl: './app.html',
//   styleUrl: './app.css'
// })
// export class App {

// }


import { Component } from '@angular/core';
import { ProductList } from './product-list/product-list';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [ProductList],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
}
