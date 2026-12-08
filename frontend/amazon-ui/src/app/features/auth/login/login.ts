
import {Component, inject, signal} from '@angular/core';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import {Router, RouterLink} from '@angular/router';
import { HttpClient } from '@angular/common/http';
import {finalize} from 'rxjs';
import {AuthService} from '../services/auth';

interface LoginResponse {
  userId: number;
  fullName: string;
  email: string;
  role: string;
  token: string;
  expiresAt: string;
}

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  private fb = inject(FormBuilder);
  private http = inject(HttpClient);
  private authService = inject(AuthService);
  private router = inject(Router);


  showPassword = false;
  isLoading = signal(false);
  errorMessage = signal('');
  successMessage = signal('');

  private readonly apiUrl =
    'https://localhost:7214/api/Users/login';

  loginForm = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]]
  });


  onSubmit(): void {
    this.errorMessage.set('');
    this.successMessage.set('');

    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.isLoading.set(true);

    this.http.post<LoginResponse>(
      this.apiUrl,
      this.loginForm.getRawValue()
    )
      .pipe(
        finalize(() => this.isLoading.set(false))
      )
      .subscribe({
        next: (response) => {
          this.authService.storeSession(response.token, {
            userId: response.userId,
            fullName: response.fullName,
            email: response.email,
            role: response.role
          });

          this.successMessage.set(
            `You are successfully logged in, ${response.fullName}!`
          );
          if (response.role === 'Admin') {
            this.router.navigate(['/admin-dashboard']);
          } else if (response.role === 'Customer') {
            this.router.navigate(['/customer-dashboard']);
          } else {
            this.errorMessage.set('Invalid user role. Please contact support.');
            this.authService.logout();
          }
        },
        error: (error) => {
          if (error.status === 401) {
            this.errorMessage.set('Invalid email or password.');
          } else if (error.status === 0) {
            this.errorMessage.set(
              'Unable to connect to the server. Please try again.'
            );
          } else {
            this.errorMessage.set(
              error.error?.message || 'Login failed. Please try again.'
            );
          }
        }
      });
  }

}
