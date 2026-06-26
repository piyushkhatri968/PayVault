import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { Router, RouterLink } from '@angular/router';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {

  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private router = inject(Router);

  errorMessages: string[]= [];
  isSubmitting: boolean = false;

  loginForm = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]]
  })

  onSubmit(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;
    this.errorMessages = [];

    const { email, password } = this.loginForm.value

    this.authService.login({ email: email!, password: password! }).subscribe({
      next: () => {
        this.router.navigate(['/dashboard']);
      },
      error: (err) => {
        console.log(err.error.errors)
        this.isSubmitting = false;
        this.errorMessages = this.extractErrors(err);
      }
    })
  }

  private extractErrors(err: any): string[] {
    // Shape 1: validation errors -> { errors: { Field: ["msg", ...] } }
    if (err.error?.errors) {
      return Object.values(err.error.errors).flat() as string[];
    }
    // Shape 2: ProblemDetails -> { detail: "msg" }
    if (err.error?.detail) {
      return [err.error.detail];
    }
    // Fallback
    return ['Login failed. Please try again.'];
  }
}
