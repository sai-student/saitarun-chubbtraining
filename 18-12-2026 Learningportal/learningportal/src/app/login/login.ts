import { Component, inject } from '@angular/core';

import { FormsModule } from '@angular/forms';

import {
  ActivatedRoute,
  Router
} from '@angular/router';

import { AuthService } from '../services/auth.service';

@Component({
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.html'
})
export class Login {

  authService = inject(AuthService);

  router = inject(Router);

  route = inject(ActivatedRoute);

  username = '';

  password = '';

  errorMessage = '';

  login() {

    const success = this.authService.login(
      this.username,
      this.password
    );

    if (success) {

      const returnUrl =
        this.route.snapshot.queryParamMap.get('returnUrl')
        ?? '/dashboard/profile';

      this.router.navigateByUrl(returnUrl);

    } else {

      this.errorMessage = 'Invalid username or password';

    }

  }

}