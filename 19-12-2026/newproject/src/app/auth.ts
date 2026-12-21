// import { Injectable, signal } from '@angular/core';

// @Injectable({
//   providedIn: 'root'
// })
// export class Auth {

//   isLoggedIn = signal(false);

//   login(username: string, password: string): boolean {

//     if (username === 'admin' && password === '1234') {

//       this.isLoggedIn.set(true);

//       return true;
//     }

//     return false;
//   }

//   logout() {
//     this.isLoggedIn.set(false);
//   }

// }

import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';

interface LoginResponse {
  accessToken: string;
  username: string;
  firstName: string;
}

@Injectable({
  providedIn: 'root'
})
export class Auth {

  http = inject(HttpClient);

  token = signal(localStorage.getItem('accessToken') ?? '');

  isLoggedIn = computed(() => this.token() !== '');

  login(username: string, password: string) {

    return this.http.post<LoginResponse>(
      'https://dummyjson.com/auth/login',
      { username, password }
    ).pipe(

      tap(response => {

        localStorage.setItem('accessToken', response.accessToken);

        this.token.set(response.accessToken);

      })

    );

  }

  logout() {

    localStorage.removeItem('accessToken');

    this.token.set('');

  }

}