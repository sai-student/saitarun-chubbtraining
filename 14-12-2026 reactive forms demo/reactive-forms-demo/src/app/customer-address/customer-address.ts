import { Component } from '@angular/core';
import { JsonPipe } from '@angular/common';

import {
  ReactiveFormsModule,
  FormGroup,
  FormControl,
  FormArray,
  Validators
} from '@angular/forms';

@Component({
  selector: 'app-customer-address',
  standalone: true,
  imports: [ReactiveFormsModule, JsonPipe],
  templateUrl: './customer-address.html',
  styleUrl: './customer-address.css'
})
export class CustomerAddress {

  maxAddresses = 5;

  customerForm = new FormGroup({

    customerName: new FormControl('', Validators.required),

    mobileNumber: new FormControl('', [
      Validators.required,
      Validators.pattern(/^[0-9]{10}$/)
    ]),

    addresses: new FormArray(
      [
        new FormControl('',Validators.required),
        new FormControl('',Validators.required)
        
      ]
    )

  });

  createAddress() {
    return new FormControl('', {
      nonNullable: true,
      validators: Validators.required
    });
  }


  get addresses() {
    return this.customerForm.controls.addresses;
  }

  addAddress() {
    if (this.addresses.length < this.maxAddresses) {
      this.addresses.push(this.createAddress());
    }
  }


  removeAddress(index: number) {
    this.addresses.removeAt(index);
  }


  clearAll() {
    this.addresses.clear();
  }

  submitForm() {
    if (this.customerForm.valid) {
      console.log(this.customerForm.value);
      alert('Customer details submitted successfully!');
    }
  }

  resetForm() {
    this.customerForm.reset();

    this.addresses.clear();
    this.addresses.push(this.createAddress());
    this.addresses.push(this.createAddress());
  }

}