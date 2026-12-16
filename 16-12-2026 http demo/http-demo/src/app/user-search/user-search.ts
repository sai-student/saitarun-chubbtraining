//switchmap

// import {
//   Component, inject, signal, OnDestroy
// } from '@angular/core';

// import {
//   Subject, switchMap, Subscription, catchError, of
// } from 'rxjs';

// import { UserService, User } from '../user-service';

// @Component({
//   selector: 'app-user-search',
//   imports: [],
//   templateUrl: './user-search.html',
//   styleUrl: './user-search.css'
// })
// export class UserSearch implements OnDestroy {

//   userService = inject(UserService);

//   searchSubject = new Subject<number>();

//   user = signal<User | null>(null);

//   subscription: Subscription;

//   constructor() {

//     this.subscription = this.searchSubject.pipe(

//       switchMap(id =>
//         this.userService.getUserById(id).pipe(
//           catchError(() => of(null))
//         )
//       )

//     ).subscribe(data => {

//       this.user.set(data);

//       console.log('Received:', data);

//     });

//   }

//   searchUser(id: number) {

//     console.log('Searching for:', id);

//     this.user.set(null);

//     this.searchSubject.next(id);

//   }

//   ngOnDestroy() {
//     this.subscription.unsubscribe();
//   }

// }

//mergemap
// import {
//   Component, inject, signal, OnDestroy
// } from '@angular/core';

// import {
//   Subject, mergeMap, Subscription, catchError, EMPTY
// } from 'rxjs';

// import { UserService, User } from '../user-service';

// @Component({
//   selector: 'app-user-search',
//   imports: [],
//   templateUrl: './user-search.html',
//   styleUrl: './user-search.css'
// })
// export class UserSearch implements OnDestroy {

//   userService = inject(UserService);

//   searchSubject = new Subject<number>();

//   users = signal<User[]>([]);

//   subscription: Subscription;

//   constructor() {

//     this.subscription = this.searchSubject.pipe(

//       mergeMap(id =>
//         this.userService.getUserById(id).pipe(
//           catchError(err => {
//             console.log('API Error:', err);
//             return EMPTY;
//           })
//         )
//       )

//     ).subscribe(data => {

//       this.users.update(oldUsers => [
//         ...oldUsers,
//         data 
//       ]);

//       console.log('Received:', data);

//     });

//   }

//   searchUser(id: number) {

//     console.log('Requesting User:', id);

//     this.searchSubject.next(id);

//   }

//   ngOnDestroy() {

//     this.subscription.unsubscribe();

//   }

// }

//debouncetime
// import {
//   Component, inject, signal, OnDestroy
// } from '@angular/core';

// import {
//   Subject,
//   debounceTime,
//   switchMap,
//   Subscription,
//   catchError,
//   of
// } from 'rxjs';

// import { UserService, User } from '../user-service';

// @Component({
//   selector: 'app-user-search',
//   imports: [],
//   templateUrl: './user-search.html',
//   styleUrl: './user-search.css'
// })
// export class UserSearch implements OnDestroy {

//   userService = inject(UserService);

//   searchSubject = new Subject<string>();

//   user = signal<User | null>(null);

//   subscription: Subscription;

//   constructor() {

//     this.subscription = this.searchSubject.pipe(

//       debounceTime(1000), // dont call the api until the user stops typing for 1 second

//       switchMap(value => {

//         console.log('Searching for:', value);

//         if (value.trim() === '') {
//           return of(null);
//         }

//         return this.userService.getUserById(
//           Number(value)
//         ).pipe(
//           catchError(() => of(null))
//         );

//       })

//     ).subscribe(data => {

//       this.user.set(data);

//       console.log('Received:', data);

//     });

//   }

//   searchUser(value: string) {

//     console.log('Typed:', value);

//     this.searchSubject.next(value);

//   }

//   ngOnDestroy() {

//     this.subscription.unsubscribe();

//   }

// }


//performance task

import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { UserService, User } from '../user-service';

@Component({
  selector: 'app-user-search',
  standalone: true,
  imports: [FormsModule],
  template: `
    <h2>User Search</h2>

    <input
      type="number"
      [(ngModel)]="userId"
      placeholder="Enter User ID"
    />

    <button (click)="searchUser()">Search User</button>

    @if (user) {
      <h3>User Details</h3>
      <p>ID: {{ user.id }}</p>
      <p>Name: {{ user.name }}</p>
      <p>Username: {{ user.username }}</p>
      <p>Email: {{ user.email }}</p>
      <p>Phone: {{ user.phone }}</p>
    }

    @if (errorMessage) {
      <p style="color: red">{{ errorMessage }}</p>
    }

    <hr>

    <button (click)="getAllUsers()">Get All Users</button>

    @if (users.length > 0) {
      <h3>All Users</h3>

      @for (u of users; track u.id) {
        <p>{{ u.id }} - {{ u.name }} - {{ u.email }}</p>
      }
    }
  `
})
export class UserSearch {

  private userService = inject(UserService);

  userId: number | null = null;

  user: User | null = null;

  users: User[] = [];

  errorMessage = '';

  // Search user by ID
  searchUser() {

    if (!this.userId || this.userId < 1) {
      this.errorMessage = 'Please enter a valid User ID';
      this.user = null;
      return;
    }

    this.errorMessage = '';
    this.user = null;

    this.userService.getUserById(Number(this.userId)).subscribe({

      next: (data) => {

        this.user = data;

        console.log('User details:', data);

      },

      error: (error) => {

        this.errorMessage = 'Unable to fetch user details';

        console.log(error);

      }

    });

  }

  // Get all users
  getAllUsers() {

    this.userService.getUsers().subscribe({

      next: (data) => {

        this.users = data;

        console.log('All users:', data);

      },

      error: (error) => {

        this.errorMessage = 'Unable to fetch users';

        console.log(error);

      }

    });

  }

}
