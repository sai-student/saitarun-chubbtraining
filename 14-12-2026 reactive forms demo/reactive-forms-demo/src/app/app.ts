
import { Component } from '@angular/core';
import { ReactiveEmployee } from './reactive-employee/reactive-employee';
import { EmployeeSkills } from './employee-skills/employee-skills';
import { CustomerAddress } from './customer-address/customer-address';
import { PurchaseOrder } from './purchase-order/purchase-order';
import { EmployeeExperience } from './employee-experience/employee-experience';
import { AccountRegistration } from './account-registration/account-registration';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [ReactiveEmployee,EmployeeSkills,CustomerAddress,PurchaseOrder,EmployeeExperience,AccountRegistration],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

}
