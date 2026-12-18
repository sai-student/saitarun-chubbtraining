import { Injectable, signal } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  isLoggedIn = signal(false);

  username = signal('');

  login(username: string, password: string): boolean {

    if (username === 'emilys' && password === 'emilyspass') {

      this.isLoggedIn.set(true);

      this.username.set(username);

      return true;

    }

    return false;
  }

  logout() {

    this.isLoggedIn.set(false);

    this.username.set('');

  }

}