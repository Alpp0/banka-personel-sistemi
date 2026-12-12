import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { AuthService } from '../../../../core/services/auth';

@Component({
  selector: 'app-login',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
  ],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  protected hidePassword = true;
  protected errorMessage = '';
  protected isSubmitting = false;
  protected readonly loginForm: FormGroup;

  private readonly formBuilder = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly changeDetector = inject(ChangeDetectorRef);

  constructor() {
    this.loginForm = this.formBuilder.nonNullable.group({
      sicilNo: ['', [Validators.required]],
      sifre: ['', [Validators.required]],
    });
  }

  protected submit(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.errorMessage = '';
    this.isSubmitting = true;

    this.authService.login(this.loginForm.getRawValue()).subscribe({
      next: () => {
        this.isSubmitting = false;
        this.errorMessage = '';
        this.changeDetector.detectChanges();
        this.router.navigate(['/dashboard']);
      },
      error: (error: unknown) => {
        if (error instanceof HttpErrorResponse) {
          if (error.status === 401) {
            this.errorMessage = 'Sicil numarasi veya sifre hatali.';
          } else if (error.status === 0) {
            this.errorMessage = 'Sunucuya baglanilamadi. API calisiyor mu kontrol et.';
          } else {
            this.errorMessage = 'Giris sirasinda bir hata olustu.';
          }
        } else {
          this.errorMessage = 'Giris sirasinda bir hata olustu.';
        }

        this.isSubmitting = false;
        this.changeDetector.detectChanges();
      },
    });
  }
}
