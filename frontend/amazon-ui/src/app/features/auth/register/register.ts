
import { Component, inject } from '@angular/core';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class Register {
  private fb = inject(FormBuilder);
  private http = inject(HttpClient);

  isLoading = false;
  errorMessage = '';
  successMessage = '';

  // Replace YOUR_PORT with the HTTPS port used by your .NET API.
  private readonly apiUrl =
    'https://localhost:7214/api/Users/register';

  registerForm = this.fb.group({
    fullName: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [
      Validators.required,
      Validators.minLength(8)
    ]],
    phoneNumber: ['', [Validators.maxLength(15)]]
  });

  onSubmit(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    this.isLoading = true;

    this.http.post(this.apiUrl, this.registerForm.value).subscribe({
      next: () => {
        this.isLoading = false;
        this.successMessage = 'Account created successfully!';
        this.registerForm.reset();
      },
      error: (error) => {
        this.isLoading = false;

        this.errorMessage =
          error.error?.message ||
          'Registration failed. Please try again.';
      }
    });
  }
}
