import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, FormArray, FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { debounceTime, distinctUntilChanged, finalize, TimeoutError } from 'rxjs';
import { CustomerContextService } from '../../../../core/services/customer-context';
import { AuthService } from '../../../../core/services/auth';
import {
  MusteriCreateRequest,
  MusteriResponse,
  MusteriService,
  CinsiyetOption,
} from '../../../../core/services/musteri';
import { SubeResponse, SubeService } from '../../../../core/services/sube';

@Component({
  selector: 'app-musteri-create',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './musteri-create.html',
  styleUrl: './musteri-create.css',
})
export class MusteriCreate {
  private readonly destroyRef = inject(DestroyRef);
  private readonly formBuilder = inject(FormBuilder);
  private readonly musteriService = inject(MusteriService);
  private readonly subeService = inject(SubeService);
  private readonly customerContext = inject(CustomerContextService);
  private readonly router = inject(Router);
  private readonly authService = inject(AuthService);

  readonly form = this.formBuilder.nonNullable.group({
    musteriTipi: [1, Validators.required],
    tckn: [''],
    vkn: [''],
    ad: [''],
    soyad: [''],
    cinsiyet: [0],
    firmaUnvani: [''],
    dogumTarihi: [''],
    eposta: ['', Validators.email],
    telefonlar: this.formBuilder.array([this.createPhoneGroup()]),
    subeId: [0, Validators.min(1)],
    il: [''],
    ilce: [''],
    mahalle: [''],
  });

  subeler: SubeResponse[] = [];
  cinsiyetler: CinsiyetOption[] = [
    { value: 1, label: 'Kadın' },
    { value: 2, label: 'Erkek' },
  ];
  isLoadingSubeler = true;
  isSubmitting = false;
  errorMessage = '';
  successMessage = '';

  constructor() {
    this.form.controls.tckn.valueChanges
      .pipe(debounceTime(300), distinctUntilChanged(), takeUntilDestroyed(this.destroyRef))
      .subscribe((value) => this.validateTcknUniqueness(value));

    this.form.controls.vkn.valueChanges
      .pipe(debounceTime(300), distinctUntilChanged(), takeUntilDestroyed(this.destroyRef))
      .subscribe((value) => this.validateVknUniqueness(value));

    this.musteriService.getCinsiyetler().subscribe({
      next: (response) => {
        if (response.length > 0) this.cinsiyetler = response;
      },
      error: () => {
        // Backend yeniden başlatılana kadar varsayılan enum seçenekleri kullanılabilir.
      },
    });

    this.subeService.getAll().subscribe({
      next: (response) => {
        this.subeler = response.filter((x) => x.aktifMi);
        this.isLoadingSubeler = false;
      },
      error: () => {
        this.errorMessage = 'Şubeler yüklenemedi.';
        this.isLoadingSubeler = false;
      },
    });
  }

  get isBireysel(): boolean {
    return this.form.controls.musteriTipi.value === 1;
  }

  get telefonlar(): FormArray { return this.form.controls.telefonlar; }

  addPhone(): void { this.telefonlar.push(this.createPhoneGroup(false)); }

  removePhone(index: number): void {
    if (this.telefonlar.length > 1) this.telefonlar.removeAt(index);
  }

  setPrimaryPhone(index: number): void {
    this.telefonlar.controls.forEach((control, currentIndex) =>
      control.get('birincilMi')?.setValue(currentIndex === index),
    );
  }

  submit(): void {
    if (this.isSubmitting) {
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';

    this.applyConditionalValidation();

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    if (this.hasIdentityConflict()) {
      this.form.markAllAsTouched();
      return;
    }

    const payload = this.buildPayload();
    const personel = this.authService.getCurrentUser();
    if (!personel) {
      this.errorMessage = 'İşlemi yapan personel bilgisi bulunamadı. Tekrar giriş yapın.';
      return;
    }
    this.isSubmitting = true;

    this.musteriService
      .create(payload, personel.id)
      .pipe(finalize(() => (this.isSubmitting = false)))
      .subscribe({
        next: (response) => {
          this.customerContext.setCustomer({
            id: response.id,
            adSoyad: this.getCustomerDisplayName(response),
            tcKimlikNo: response.tckn ?? '',
            musteriNo: response.musteriNo ?? null,
            eposta: response.eposta ?? null,
            aktifMi: response.aktifMi,
          });

          this.successMessage = 'Müşteri başarıyla oluşturuldu.';
          this.router.navigate(['/dashboard/musteri/detay']);
        },
        error: (error: unknown) => {
          if (error instanceof TimeoutError || (error as { name?: string })?.name === 'TimeoutError') {
            this.errorMessage = 'İşlem zaman aşımına uğradı. Lütfen tekrar deneyin.';
            return;
          }

          if (error instanceof HttpErrorResponse) {
            const serverMessage = this.extractServerErrorMessage(error.error);
            if (serverMessage) {
              this.errorMessage = serverMessage;
              return;
            }

            if (error.status === 400 || error.status === 409) {
              this.errorMessage = 'Gönderilen müşteri bilgileri geçersiz.';
              return;
            }
          }

          this.errorMessage = 'Müşteri oluşturulurken bir hata oluştu.';
        },
      });
  }

  private applyConditionalValidation(): void {
    const tckn = this.form.controls.tckn;
    const ad = this.form.controls.ad;
    const soyad = this.form.controls.soyad;
    const vkn = this.form.controls.vkn;
    const firmaUnvani = this.form.controls.firmaUnvani;
    const cinsiyet = this.form.controls.cinsiyet;

    tckn.clearValidators();
    ad.clearValidators();
    soyad.clearValidators();
    vkn.clearValidators();
    firmaUnvani.clearValidators();
    cinsiyet.clearValidators();

    if (this.isBireysel) {
      tckn.setValidators([Validators.required, Validators.pattern(/^\d{11}$/)]);
      ad.setValidators([Validators.required]);
      soyad.setValidators([Validators.required]);
      cinsiyet.setValidators([Validators.min(1)]);
    } else {
      vkn.setValidators([Validators.required, Validators.pattern(/^\d{10}$/)]);
      firmaUnvani.setValidators([Validators.required]);
    }

    tckn.updateValueAndValidity({ emitEvent: false });
    ad.updateValueAndValidity({ emitEvent: false });
    soyad.updateValueAndValidity({ emitEvent: false });
    vkn.updateValueAndValidity({ emitEvent: false });
    firmaUnvani.updateValueAndValidity({ emitEvent: false });
    cinsiyet.updateValueAndValidity({ emitEvent: false });

    if (this.isBireysel) {
      this.clearControlError(vkn, 'duplicate');
    } else {
      this.clearControlError(tckn, 'duplicate');
    }
  }

  private validateTcknUniqueness(value: string): void {
    const tckn = value.trim();
    const control = this.form.controls.tckn;

    if (!this.isBireysel || tckn.length !== 11 || control.hasError('pattern')) {
      this.clearControlError(control, 'duplicate');
      return;
    }

    this.musteriService.checkTcknExists(tckn).subscribe({
      next: (exists) => this.setDuplicateError(control, exists, 'Bu T.C. kimlik numarası zaten kayıtlı.'),
      error: () => this.clearControlError(control, 'duplicate'),
    });
  }

  private validateVknUniqueness(value: string): void {
    const vkn = value.trim();
    const control = this.form.controls.vkn;

    if (this.isBireysel || vkn.length !== 10 || control.hasError('pattern')) {
      this.clearControlError(control, 'duplicate');
      return;
    }

    this.musteriService.checkVknExists(vkn).subscribe({
      next: (exists) => this.setDuplicateError(control, exists, 'Bu VKN zaten kayıtlı.'),
      error: () => this.clearControlError(control, 'duplicate'),
    });
  }

  private buildPayload(): MusteriCreateRequest {
    const raw = this.form.getRawValue();

    return {
      musteriTipi: raw.musteriTipi,
      tckn: this.isBireysel ? this.nullIfEmpty(raw.tckn) : null,
      vkn: this.isBireysel ? null : this.nullIfEmpty(raw.vkn),
      ad: this.isBireysel ? this.nullIfEmpty(raw.ad) : null,
      soyad: this.isBireysel ? this.nullIfEmpty(raw.soyad) : null,
      cinsiyet: this.isBireysel && raw.cinsiyet > 0 ? raw.cinsiyet : null,
      firmaUnvani: this.isBireysel ? null : this.nullIfEmpty(raw.firmaUnvani),
      dogumTarihi: this.nullIfEmpty(raw.dogumTarihi),
      eposta: this.nullIfEmpty(raw.eposta),
      subeId: raw.subeId,
      telefonNo: null,
      telefonlar: raw.telefonlar
        .map((telefon) => ({ telefonNo: telefon.telefonNo.trim(), birincilMi: telefon.birincilMi }))
        .filter((telefon) => telefon.telefonNo.length > 0),
      il: this.nullIfEmpty(raw.il),
      ilce: this.nullIfEmpty(raw.ilce),
      mahalle: this.nullIfEmpty(raw.mahalle),
    };
  }

  private getCustomerDisplayName(response: MusteriResponse): string {
    const fullName = `${response.ad ?? ''} ${response.soyad ?? ''}`.trim();
    return fullName || response.firmaUnvani || 'Yeni Müşteri';
  }

  private nullIfEmpty(value: string): string | null {
    const trimmed = value.trim();
    return trimmed ? trimmed : null;
  }

  private hasMessage(error: unknown): error is { message: string } {
    return typeof error === 'object' && error !== null && 'message' in error && typeof error.message === 'string' && error.message.trim().length > 0;
  }

  private hasIdentityConflict(): boolean {
    return this.form.controls.tckn.hasError('duplicate') || this.form.controls.vkn.hasError('duplicate');
  }

  private setDuplicateError(control: AbstractControl, exists: boolean, message: string): void {
    const errors = { ...(control.errors ?? {}) };

    if (exists) {
      errors['duplicate'] = message;
    } else {
      delete errors['duplicate'];
    }

    control.setErrors(Object.keys(errors).length > 0 ? errors : null);
  }

  private clearControlError(control: AbstractControl, key: string): void {
    if (!control.errors?.[key]) {
      return;
    }

    const errors = { ...control.errors };
    delete errors[key];
    control.setErrors(Object.keys(errors).length > 0 ? errors : null);
  }

  private extractServerErrorMessage(error: unknown): string {
    if (typeof error === 'string') {
      return this.sanitizeServerMessage(error);
    }

    if (this.hasMessage(error)) {
      return this.sanitizeServerMessage(error.message);
    }

    return '';
  }

  private sanitizeServerMessage(message: string): string {
    const trimmed = message.trim();
    if (!trimmed) {
      return '';
    }

    if (trimmed.includes('<html') || trimmed.includes('<!DOCTYPE')) {
      return 'Sunucuda beklenmeyen bir hata oluştu.';
    }

    const systemExceptionMatch = trimmed.match(/System\.Exception:\s*([^\r\n]+)/i);
    if (systemExceptionMatch?.[1]) {
      return systemExceptionMatch[1].trim();
    }

    if (trimmed.includes(' at ') && trimmed.length > 200) {
      return 'Sunucuda beklenmeyen bir hata oluştu.';
    }

    return trimmed;
  }

  private createPhoneGroup(primary = true) {
    return this.formBuilder.nonNullable.group({ telefonNo: [''], birincilMi: [primary] });
  }
}
