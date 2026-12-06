
import {Component, inject, signal} from '@angular/core';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { RouterLink } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import {finalize} from 'rxjs';

interface LoginResponse {
  userId: number;
  fullName: string;
  email: string;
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
          sessionStorage.setItem('authToken', response.token);

          sessionStorage.setItem(
            'currentUser',
            JSON.stringify({
              userId: response.userId,
              fullName: response.fullName,
              email: response.email
            })
          );

          this.successMessage.set(
            `You are successfully logged in, ${response.fullName}!`
          );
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
