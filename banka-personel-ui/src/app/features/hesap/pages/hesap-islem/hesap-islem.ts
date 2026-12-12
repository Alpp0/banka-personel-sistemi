import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { TimeoutError, firstValueFrom } from 'rxjs';
import { AuthService } from '../../../../core/services/auth';
import { CustomerContextService } from '../../../../core/services/customer-context';
import { HesapResponse, HesapService } from '../../../../core/services/hesap';
import {
  HesapHareketService,
  ParaCekRequest,
  ParaYatirRequest,
} from '../../../../core/services/hesap-hareket';

@Component({
  selector: 'app-hesap-islem',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './hesap-islem.html',
  styleUrl: './hesap-islem.css',
})
export class HesapIslem implements OnInit {
  private readonly formBuilder = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly customerContext = inject(CustomerContextService);
  private readonly hesapService = inject(HesapService);
  private readonly hesapHareketService = inject(HesapHareketService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly selectedCustomer = this.customerContext.selectedCustomer;
  readonly currentUser = this.authService.getCurrentUser();

  hesaplar: HesapResponse[] = [];
  isLoadingAccounts = false;
  isSubmitting = false;
  errorMessage = '';
  successMessage = '';

  readonly form = this.formBuilder.nonNullable.group({
    hesapId: [0, [Validators.required, Validators.min(1)]],
    islemTipi: ['yatir', Validators.required],
    tutar: [0, [Validators.required, Validators.min(0.1)]],
    aciklama: [''],
  });

  ngOnInit(): void {
    void this.loadAccounts();
  }

  async loadAccounts(): Promise<void> {
    const customer = this.selectedCustomer();

    if (!customer) {
      this.errorMessage = 'İşlem yapmak için önce müşteri seçilmelidir.';
      this.hesaplar = [];
      return;
    }

    this.isLoadingAccounts = true;
    this.errorMessage = '';

    try {
      this.hesaplar = await firstValueFrom(this.hesapService.getByMusteriId(customer.id));

      if (this.hesaplar.length > 0 && this.form.getRawValue().hesapId === 0) {
        this.form.patchValue({ hesapId: this.hesaplar[0].id });
      }
    } catch (error: unknown) {
      this.hesaplar = [];

      if (error instanceof TimeoutError || (error as { name?: string })?.name === 'TimeoutError') {
        this.errorMessage = 'Hesaplar alınırken zaman aşımı oluştu.';
      } else if (error instanceof HttpErrorResponse && error.status === 404) {
        this.errorMessage = 'Seçili müşteriye ait hesap bulunamadı.';
      } else {
        this.errorMessage = 'Hesaplar alınırken bir hata oluştu.';
      }
    } finally {
      this.isLoadingAccounts = false;
      this.cdr.detectChanges();
    }
  }

  async submit(): Promise<void> {
    const currentUser = this.currentUser;

    this.errorMessage = '';
    this.successMessage = '';

    if (this.isSubmitting) {
      return;
    }

    if (!currentUser) {
      this.errorMessage = 'Personel bilgisi bulunamadı.';
      return;
    }

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const raw = this.form.getRawValue();

    this.isSubmitting = true;

    try {
      if (raw.islemTipi === 'yatir') {
        const payload: ParaYatirRequest = {
          hesapId: raw.hesapId,
          tutar: raw.tutar,
          aciklama: raw.aciklama || null,
        };

        await firstValueFrom(this.hesapHareketService.paraYatir(payload, currentUser.id));
        this.successMessage = 'Para yatırma işlemi başarılı.';
      } else {
        const payload: ParaCekRequest = {
          hesapId: raw.hesapId,
          tutar: raw.tutar,
          aciklama: raw.aciklama || null,
        };

        await firstValueFrom(this.hesapHareketService.paraCek(payload, currentUser.id));
        this.successMessage = 'Para çekme işlemi başarılı.';
      }

      this.form.patchValue({
        islemTipi: 'yatir',
        tutar: 0,
        aciklama: '',
      });

      await this.loadAccounts();
    } catch (error: unknown) {
      if (error instanceof TimeoutError || (error as { name?: string })?.name === 'TimeoutError') {
        this.errorMessage = 'İşlem zaman aşımına uğradı.';
      } else if (error instanceof HttpErrorResponse) {
        if (typeof error.error === 'string' && error.error.trim()) {
          this.errorMessage = error.error;
        } else if (error.status === 400) {
          this.errorMessage = 'Gönderilen işlem bilgileri geçersiz.';
        } else if (error.status === 404) {
          this.errorMessage = 'Hesap bulunamadı.';
        } else {
          this.errorMessage = 'İşlem sırasında beklenmeyen bir hata oluştu.';
        }
      } else {
        this.errorMessage = 'İşlem sırasında beklenmeyen bir hata oluştu.';
      }
    } finally {
      this.isSubmitting = false;
      this.cdr.detectChanges();
    }
  }
  formatMoney(value: number, doviz: number): string {
    const currency = doviz === 2 ? 'USD' : doviz === 3 ? 'EUR' : 'TRY';

    return new Intl.NumberFormat('tr-TR', {
      style: 'currency',
      currency,
    }).format(value);
  }
}
