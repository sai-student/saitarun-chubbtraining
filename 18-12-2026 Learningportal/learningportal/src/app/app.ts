import { Component, inject, signal } from '@angular/core';

import {
  Router,
  RouterLink,
  RouterOutlet,
  NavigationEnd
} from '@angular/router';

import { filter } from 'rxjs';

import { AuthService } from './services/auth.service';

@Component({
  selector: 'app-root',
  imports: [RouterLink, RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

  router = inject(Router);

  authService = inject(AuthService);

  currentRoute = signal('/');

  constructor() {

    this.currentRoute.set(this.router.url);

    this.router.events
      .pipe(
        filter(event => event instanceof NavigationEnd)
      )
      .subscribe((event: NavigationEnd) => {

        this.currentRoute.set(event.urlAfterRedirects);

      });

  }

  logout() {

    this.authService.logout();

    this.router.navigate(['/']);

  }

}