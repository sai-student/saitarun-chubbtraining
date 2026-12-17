// import { Component, signal } from '@angular/core';
// import { Employee } from './employee/employee';

// @Component({
//   selector: 'app-root',
//   imports: [Employee],
//   templateUrl: './app.html',
//   styleUrl: './app.css'
// })
// export class App {

//   showEmployee = signal(false);

//   salary = signal(50000);

//   showComponent() {
//     this.showEmployee.set(true);
//   }

//   hideComponent() {
//     this.showEmployee.set(false);
//   }

//   increaseSalary() {
//     this.salary.update(value => value + 5000);
//   }

// }

//custom directives
// import { Component } from '@angular/core';
// import { Highlight } from './highlight';
// import { Changefont } from './changefont';

// @Component({
//   selector: 'app-root',
//   imports: [Highlight,Changefont],
//   templateUrl: './app.html',
//   styleUrl: './app.css'
// })
// export class App {

// }


//PIPES

// import { Component } from '@angular/core';

// import {
//   UpperCasePipe,
//   LowerCasePipe,
//   TitleCasePipe,
//   CurrencyPipe,
//   DatePipe,
//   PercentPipe,
//   DecimalPipe,
//   SlicePipe,
//   JsonPipe
// } from '@angular/common';

// @Component({
//   selector: 'app-root',
//   imports: [
//     UpperCasePipe,
//     LowerCasePipe,
//     TitleCasePipe,
//     CurrencyPipe,
//     DatePipe,
//     PercentPipe,
//     DecimalPipe,
//     SlicePipe,
//     JsonPipe
//   ],
//   templateUrl: './app.html',
//   styleUrl: './app.css'
// })
// export class App {

//   name = 'john david';

//   salary = 50000;

//   joiningDate = new Date(2025, 8, 15);

//   performance = 0.85;

//   rating = 4.5678;

//   employee = {
//     id: 101,
//     name: 'John David',
//     department: 'IT',
//     salary: 50000,
//     designation: 'Software Developer'
//   };

// }


// import { Component } from '@angular/core';
// import { MaskPipe } from './mask-pipe';

// @Component({
//   selector: 'app-root',
//   imports: [MaskPipe],
//   templateUrl: './app.html',
//   styleUrl: './app.css'
// })
// export class App {

//   policyNumber = '123456789012';

//   accountNumber = '987654321098';

//   mobileNumber = '9876543210';

// }



import { Component } from '@angular/core';

import { CurrencyPipe } from '@angular/common';

import { GradePipe } from './grade-pipe';
import { FileSizePipe } from './file-size-pipe';
import { DiscountPipe } from './discount-pipe';
import { Card } from './card/card';

@Component({
  selector: 'app-root',

  imports: [
    GradePipe,
    FileSizePipe,
    DiscountPipe,
    CurrencyPipe,
    Card
  ],

  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

}

