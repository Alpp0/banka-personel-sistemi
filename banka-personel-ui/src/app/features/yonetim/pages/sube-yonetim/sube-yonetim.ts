import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { AuthService } from '../../../../core/services/auth';
import { SubeResponse, SubeService } from '../../../../core/services/sube';

@Component({
  selector: 'app-sube-yonetim',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './sube-yonetim.html',
  styleUrl: './sube-yonetim.css',
})
export class SubeYonetim {
  private readonly formBuilder = inject(FormBuilder);
  private readonly changeDetectorRef = inject(ChangeDetectorRef);
  private readonly subeService = inject(SubeService);
  private readonly authService = inject(AuthService);

  readonly currentUser = this.authService.getCurrentUser();
  readonly canManage = this.currentUser?.yonetimYetkisiVarMi ?? false;

  readonly form = this.formBuilder.nonNullable.group({
    subeAdi: ['', [Validators.required, Validators.minLength(2)]],
    sehir: ['', [Validators.required, Validators.minLength(2)]],
    ilce: ['', [Validators.required, Validators.minLength(2)]],
  });

  subeler: SubeResponse[] = [];
  errorMessage = '';
  successMessage = '';
  isSubmitting = false;
  isLoading = true;
  isRefreshing = false;
  processingSubeId: number | null = null;
  processingAction: 'activate' | 'deactivate' | null = null;
  private retryScheduled = false;

  ngOnInit(): void {
    void this.loadSubeler();
  }

  submit(): void {
    if (!this.canManage || !this.currentUser) {
      this.errorMessage = 'Bu ekran sadece yönetim yetkisi olan personel için kullanılabilir.';
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;

    this.subeService
      .create(this.form.getRawValue(), this.currentUser.id)
      .pipe(finalize(() => (this.isSubmitting = false)))
      .subscribe({
        next: (response) => {
          this.subeler = [...this.subeler, response].sort((a, b) => a.subeKodu.localeCompare(b.subeKodu));
          this.form.reset({ subeAdi: '', sehir: '', ilce: '' });
          this.successMessage = 'Şube başarıyla oluşturuldu.';
          this.changeDetectorRef.detectChanges();
        },
        error: (error) => {
          this.errorMessage = this.resolveError(error, 'Şube oluşturulurken bir hata oluştu.');
          this.changeDetectorRef.detectChanges();
        },
      });
  }

  deactivateSube(sube: SubeResponse): void {
    if (!this.canManage || !this.currentUser) {
      this.errorMessage = 'Bu işlem için yönetim yetkisi gerekiyor.';
      return;
    }

    const confirmed = window.confirm(
      `${sube.subeAdi} şubesini pasif duruma almak istiyor musunuz?`,
    );

    if (!confirmed) {
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';
    this.processingSubeId = sube.id;
    this.processingAction = 'deactivate';

    this.subeService
      .deactivate(sube.id, this.currentUser.id)
      .pipe(finalize(() => {
        this.processingSubeId = null;
        this.processingAction = null;
        this.changeDetectorRef.detectChanges();
      }))
      .subscribe({
        next: () => {
          this.subeler = this.subeler.map((item) =>
            item.id === sube.id ? { ...item, aktifMi: false } : item,
          );
          this.successMessage = `${sube.subeAdi} şubesi başarıyla pasif duruma alındı.`;
          this.changeDetectorRef.detectChanges();
        },
        error: (error) => {
          this.errorMessage = this.resolveError(error, 'Şube pasife alınırken bir hata oluştu.');
          this.changeDetectorRef.detectChanges();
        },
      });
  }

  activateSube(sube: SubeResponse): void {
    if (!this.canManage || !this.currentUser) {
      this.errorMessage = 'Bu işlem için yönetim yetkisi gerekiyor.';
      return;
    }

    const confirmed = window.confirm(
      `${sube.subeAdi} şubesini tekrar aktif etmek istiyor musunuz?`,
    );

    if (!confirmed) {
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';
    this.processingSubeId = sube.id;
    this.processingAction = 'activate';

    this.subeService
      .activate(sube.id, this.currentUser.id)
      .pipe(finalize(() => {
        this.processingSubeId = null;
        this.processingAction = null;
        this.changeDetectorRef.detectChanges();
      }))
      .subscribe({
        next: () => {
          this.subeler = this.subeler.map((item) =>
            item.id === sube.id ? { ...item, aktifMi: true } : item,
          );
          this.successMessage = `${sube.subeAdi} şubesi başarıyla tekrar aktif edildi.`;
          this.changeDetectorRef.detectChanges();
        },
        error: (error) => {
          this.errorMessage = this.resolveError(error, 'Şube aktif edilirken bir hata oluştu.');
          this.changeDetectorRef.detectChanges();
        },
      });
  }

  private async loadSubeler(): Promise<void> {
    this.isLoading = !this.subeler.length;
    this.isRefreshing = !!this.subeler.length;
    this.errorMessage = '';

    this.subeService
      .getAll()
      .pipe(
        finalize(() => {
          this.isLoading = false;
          this.isRefreshing = false;
          this.changeDetectorRef.detectChanges();
        }),
      )
      .subscribe({
        next: (response) => {
          this.subeler = response.sort((a, b) => a.subeKodu.localeCompare(b.subeKodu));
          this.changeDetectorRef.detectChanges();
        },
        error: (error) => {
          this.errorMessage = this.resolveError(error, 'Şubeler yüklenemedi.');
          this.changeDetectorRef.detectChanges();
          this.retryLoadSubeler();
        },
      });
  }

  reloadSubeler(): void {
    void this.loadSubeler();
  }

  private retryLoadSubeler(): void {
    if (this.retryScheduled) {
      return;
    }

    this.retryScheduled = true;

    window.setTimeout(() => {
      this.retryScheduled = false;

      if (!this.subeler.length) {
        void this.loadSubeler();
      }
    }, 1500);
  }

  private resolveError(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse) {
      if (typeof error.error === 'string' && error.error.trim()) {
        return error.error;
      }
    }

    return fallback;
  }
}
