import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, ChangeDetectorRef } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { TimeoutError, firstValueFrom } from 'rxjs';
import { AuthService } from '../../../../core/services/auth';
import { CustomerContextService } from '../../../../core/services/customer-context';
import { HesapCreateRequest, HesapResponse, HesapService } from '../../../../core/services/hesap';

type SelectOption = {
  value: number;
  label: string;
  hint: string;
};

@Component({
  selector: 'app-hesap-create',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './hesap-create.html',
  styleUrl: './hesap-create.css',
})
export class HesapCreate {
  private readonly formBuilder = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly customerContext = inject(CustomerContextService);
  private readonly hesapService = inject(HesapService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly selectedCustomer = this.customerContext.selectedCustomer;
  readonly currentUser = this.authService.getCurrentUser();

  readonly hesapTipleri: SelectOption[] = [
    { value: 1, label: 'Vadesiz', hint: 'Günlük bankacılık işlemleri için.' },
    { value: 2, label: 'Vadeli', hint: 'Faiz getirili birikim hesabı için.' },
    { value: 3, label: 'Yatırım', hint: 'Yatırım işlemlerine uygun hesap türü.' },
  ];

  readonly dovizTipleri: SelectOption[] = [
    { value: 1, label: 'TRY', hint: 'Turk lirasi hesabi.' },
    { value: 2, label: 'USD', hint: 'Dolar hesabi.' },
    { value: 3, label: 'EUR', hint: 'Euro hesabi.' },
  ];

  readonly form = this.formBuilder.nonNullable.group({
    hesapTipi: [1, Validators.required],
    doviz: [1, Validators.required],
  });

  isSubmitting = false;
  errorMessage = '';
  successMessage = '';
  createdAccount: HesapResponse | null = null;

  async submit(): Promise<void> {
    this.errorMessage = '';
    this.successMessage = '';

    const selectedCustomer = this.selectedCustomer();
    const currentUser = this.currentUser;

    if (this.isSubmitting) {
      return;
    }

    if (!selectedCustomer || !currentUser) {
      this.errorMessage = 'Hesap acmak icin musteri ve personel bilgisi bulunmalidir.';
      return;
    }

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const payload: HesapCreateRequest = {
      musteriId: selectedCustomer.id,
      subeId: currentUser.subeId,
      hesapTipi: this.form.getRawValue().hesapTipi,
      doviz: this.form.getRawValue().doviz,
    };

    this.isSubmitting = true;

    try {
      console.log('Hesap açma isteği başlıyor:', payload);
      const response = await firstValueFrom(
        this.hesapService.create(payload, currentUser.id, currentUser.sicilNo),
      );

      console.log('Hesap başarıyla oluşturuldu:', response);
      this.isSubmitting = false;
      this.createdAccount = response;
      this.successMessage = 'Seçili müşteri için hesap başarıyla açıldı.';
      this.errorMessage = '';
      this.cdr.detectChanges();
    } catch (error: unknown) {
      console.error('Hesap açma hatası:', error);
      this.isSubmitting = false;

      if (error instanceof TimeoutError || (error as { name?: string })?.name === 'TimeoutError') {
        this.errorMessage = 'Hesap açma işlemi zaman aşımına uğradı.';
      } else if (error instanceof HttpErrorResponse) {
        if (typeof error.error === 'string' && error.error.trim()) {
          this.errorMessage = error.error;
        } else if (error.status === 400) {
          this.errorMessage = 'Gönderilen hesap bilgileri geçersiz.';
        } else if (error.status === 404) {
          this.errorMessage = 'Müşteri, şube veya personel bilgisi bulunamadı.';
        } else if (error.status === 500 || error.status === 503) {
          this.errorMessage = 'Sunucu veya veritabanı kaynaklı bir hata oluştu.';
        } else {
          this.errorMessage = 'Hesap açılırken beklenmeyen bir hata oluştu.';
        }
      } else {
        this.errorMessage = 'Hesap açılırken beklenmeyen bir hata oluştu.';
      }

      this.successMessage = '';
      this.cdr.detectChanges();
    }
  }
}
