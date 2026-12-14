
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
  selector: 'app-employee-experience',

  imports: [ReactiveFormsModule, JsonPipe],

  templateUrl: './employee-experience.html',

  styleUrl: './employee-experience.css'
})

export class EmployeeExperience {

  employeeForm = new FormGroup({

    employeeName: new FormControl('', Validators.required),

    email: new FormControl('', [
      Validators.required,
      Validators.email
    ]),

    experiences: new FormArray([

      this.createExperience('Infosys', 'Software Engineer', 3, 45000),

      this.createExperience('Microsoft', 'Senior Developer', 4, 85000)

    ])

  });


  // Creating one experience FormGroup

  createExperience(
    companyName = '',
    designation = '',
    years = 0,
    salary = 0
  ) {

    return new FormGroup({

      companyName: new FormControl(
        companyName,
        Validators.required
      ),

      designation: new FormControl(
        designation,
        Validators.required
      ),

      years: new FormControl(years, [
        Validators.required,
        Validators.min(0)
      ]),

      salary: new FormControl(salary, [
        Validators.required,
        Validators.min(0)
      ])

    });

  }


  // Accessing FormArray

  get experiences() {

    return this.employeeForm.controls.experiences;

  }


  // Adding new experience

  addExperience() {

    this.experiences.push(this.createExperience());

  }


  // Removing experience

  removeExperience(index: number) {

    this.experiences.removeAt(index);

  }


  // Calculating total experience

  get totalExperience() {

    let total = 0;

    for (let experience of this.experiences.controls) {

      let years = experience.controls.years.value ?? 0;

      total += years;

    }

    return total;

  }


  // Submit form

  submitForm() {

    if (this.employeeForm.valid && this.experiences.length > 0) {

      console.log(this.employeeForm.value);

      console.log('Total Companies:', this.experiences.length);

      console.log('Total Experience:', this.totalExperience);

    }

  }

}
