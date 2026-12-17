import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-policies',
  imports: [RouterLink],
  templateUrl: './policies.html',
  styleUrl: './policies.css'
})
export class Policies {

  policies = [
    {
      id: 101,
      name: 'Health Insurance',
      description: 'Provides medical and hospitalization coverage.'
    },
    {
      id: 102,
      name: 'Life Insurance',
      description: 'Provides financial protection for your family.'
    },
    {
      id: 103,
      name: 'Vehicle Insurance',
      description: 'Provides protection for your vehicle.'
    }
  ];

}