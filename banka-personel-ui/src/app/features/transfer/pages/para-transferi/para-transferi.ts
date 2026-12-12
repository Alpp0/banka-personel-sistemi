import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../../../core/services/auth';
import { CustomerContextService } from '../../../../core/services/customer-context';
import { HesapResponse, HesapService } from '../../../../core/services/hesap';
import { TransferService } from '../../../../core/services/transfer';

@Component({
  selector: 'app-para-transferi',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './para-transferi.html',
  styleUrl: './para-transferi.css',
})
export class ParaTransferi implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly hesap = inject(HesapService);
  private readonly transfer = inject(TransferService);
  private readonly auth = inject(AuthService);
  private readonly customer = inject(CustomerContextService);
  private readonly cdr = inject(ChangeDetectorRef);
  readonly selectedCustomer = this.customer.selectedCustomer;
  readonly currentUser = this.auth.getCurrentUser();
  hesaplar: HesapResponse[] = [];
  alici: HesapResponse | null = null;
  errorMessage = '';
  successMessage = '';
  isLoadingAccounts = false;
  isFindingRecipient = false;
  isSubmitting = false;
  showConfirmation = false;
  dailyRemaining = 50000;
  readonly form = this.fb.nonNullable.group({
    gonderenHesapId: [0, Validators.min(1)],
    transferTipi: [2],
    aliciIban: ['', [Validators.required, Validators.pattern(/^TR\d{24}$/)]],
    tutar: [0, Validators.min(0.01)],
    aciklama: [''],
  });
  get transferTipiLabel(): string {
    return this.form.controls.transferTipi.value === 1 ? 'Havale' : 'EFT';
  }
  ngOnInit(): void {
    void this.loadAccounts();
  }
  async loadAccounts(): Promise<void> {
    const m = this.selectedCustomer();
    if (!m) {
      this.errorMessage = 'Transfer için önce müşteri seçilmelidir.';
      return;
    }
    this.isLoadingAccounts = true;
    this.errorMessage = '';
    try {
      this.hesaplar = (await firstValueFrom(this.hesap.getByMusteriId(m.id))).filter(
        (x) => x.hesapDurumu === 1,
      );
      if (this.hesaplar[0] && this.form.controls.gonderenHesapId.value === 0) {
        this.form.patchValue({ gonderenHesapId: this.hesaplar[0].id });
      }
    } catch {
      this.hesaplar = [];
      this.errorMessage = 'Hesaplar alınamadı. Bağlantıyı kontrol edip tekrar deneyin.';
    } finally {
      this.isLoadingAccounts = false;
      this.cdr.detectChanges();
    }
  }
  async find(): Promise<void> {
    this.errorMessage = '';
    this.alici = null;
    if (this.form.controls.aliciIban.invalid) {
      this.form.controls.aliciIban.markAsTouched();
      return;
    }
    this.isFindingRecipient = true;
    try {
      const iban = this.form.controls.aliciIban.value.trim().toUpperCase();
      this.form.controls.aliciIban.setValue(iban);
      const h = await firstValueFrom(this.hesap.getByIban(iban));
      if (h.hesapDurumu !== 1) throw new Error('Alıcı hesap pasif.');
      this.alici = h;
    } catch (e) {
      this.errorMessage = this.getErrorMessage(e, 'Alıcı IBAN bulunamadı.');
    } finally {
      this.isFindingRecipient = false;
      this.cdr.detectChanges();
    }
  }
  async submit(): Promise<void> {
    const u = this.auth.getCurrentUser(),
      v = this.form.getRawValue();
    this.errorMessage = '';
    this.successMessage = '';
    if (!u || !this.alici || this.form.invalid) {
      this.errorMessage = 'Gönderen hesap, alıcı IBAN ve tutar bilgilerini kontrol edin.';
      return;
    }
    if (v.gonderenHesapId === this.alici.id) {
      this.errorMessage = 'Gönderen ve alıcı hesap aynı olamaz.';
      return;
    }
    const gonderen = this.hesaplar.find((hesap) => hesap.id === v.gonderenHesapId);
    if (!gonderen || gonderen.doviz !== this.alici.doviz) {
      this.errorMessage = 'Farklı döviz türündeki hesaplar arasında transfer yapılamaz.';
      return;
    }
    if (gonderen.bakiye < v.tutar) {
      this.errorMessage = 'Gönderen hesap bakiyesi yetersiz.';
      return;
    }
    if (!this.showConfirmation) {
      try {
        const today = new Date().toDateString();
        const transfers = await firstValueFrom(this.transfer.getByHesapId(gonderen.id));
        const todayTotal = transfers
          .filter((transfer) => transfer.gonderenHesapId === gonderen.id && new Date(transfer.islemTarihi).toDateString() === today)
          .reduce((total, transfer) => total + transfer.tutar, 0);
        this.dailyRemaining = Math.max(0, 50000 - todayTotal);
      } catch { this.dailyRemaining = 50000; }
      if (v.tutar > this.dailyRemaining) {
        this.errorMessage = 'Günlük kalan transfer limiti yetersiz.';
        this.cdr.detectChanges();
        return;
      }
      this.showConfirmation = true;
      this.cdr.detectChanges();
      return;
    }
    this.isSubmitting = true;
    try {
      await firstValueFrom(
        this.transfer.create(
          {
            gonderenHesapId: v.gonderenHesapId,
            aliciHesapId: this.alici.id,
            aliciIban: this.alici.iban,
            aliciAdSoyad: null,
            transferTipi: v.transferTipi,
            tutar: v.tutar,
            aciklama: v.aciklama || null,
            transferDurum: 1,
          },
          u.id,
        ),
      );
      this.successMessage = `${this.transferTipiLabel} işlemi başarıyla tamamlandı.`;
      this.showConfirmation = false;
      this.form.patchValue({ tutar: 0, aciklama: '' });
      await this.loadAccounts();
    } catch (e: unknown) {
      this.errorMessage = this.getErrorMessage(e, `${this.transferTipiLabel} işlemi tamamlanamadı.`);
    } finally {
      this.isSubmitting = false;
      this.cdr.detectChanges();
    }
  }

  cancelConfirmation(): void { this.showConfirmation = false; }

  get selectedSender(): HesapResponse | undefined { return this.hesaplar.find(x => x.id === this.form.controls.gonderenHesapId.value); }

  formatMoney(value: number, doviz: number): string {
    return new Intl.NumberFormat('tr-TR', {
      style: 'currency',
      currency: doviz === 2 ? 'USD' : doviz === 3 ? 'EUR' : 'TRY',
    }).format(value);
  }

  private getErrorMessage(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse && typeof error.error === 'string' && error.error.trim()) {
      return error.error;
    }
    return fallback;
  }
}
