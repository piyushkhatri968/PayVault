import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { Router, RouterLink } from '@angular/router';

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css'
})
export class RegisterComponent {
  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private router = inject(Router);

  errorMessages: string[] = [];
  isSubmitting: boolean = false;

  registerForm = this.fb.group({
    name: [''],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]]
  })

  onSubmit(): void {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;
    this.errorMessages = [];

    const { name, email, password } = this.registerForm.value

    this.authService.register({ name: name ?? '', email: email!, password: password! }).subscribe({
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
