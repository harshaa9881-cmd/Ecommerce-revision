
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';

import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './login.html'
})
export class Login {
  private authService = inject(AuthService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  email = '';
  password = '';

  isLoading = false;
  errorMessage = '';

  onLogin(): void {
    this.errorMessage = '';

    if (!this.email.trim() || !this.password) {
      this.errorMessage = 'Enter your email and password.';
      return;
    }

    this.isLoading = true;

    this.authService.login({
      email: this.email.trim(),
      password: this.password
    }).subscribe({
      next: (response) => {
        this.isLoading = false;

        const returnUrl =
          this.route.snapshot.queryParamMap.get('returnUrl');

        if (returnUrl?.startsWith('/')) {
          this.router.navigateByUrl(returnUrl);
          return;
        }

        if (response.role === 'Admin') {
          this.router.navigate(['/categories']);
        } else {
          this.router.navigate(['/products']);
        }
      },
      error: (error) => {
        this.isLoading = false;

        this.errorMessage =
          error.error?.message ||
          'Unable to login. Please check your credentials.';
      }
    });
  }
}
