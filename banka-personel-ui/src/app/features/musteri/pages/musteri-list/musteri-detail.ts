import { CommonModule, DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormArray, FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { firstValueFrom, TimeoutError } from 'rxjs';
import { CustomerContextService } from '../../../../core/services/customer-context';
import { AuthService } from '../../../../core/services/auth';
import { HesapHareketResponse, HesapHareketService } from '../../../../core/services/hesap-hareket';
import { HesapResponse, HesapService } from '../../../../core/services/hesap';
import {
  CinsiyetOption,
  MusteriDetayResponse,
  MusteriService,
  MusteriUpdateRequest,
} from '../../../../core/services/musteri';

@Component({
  selector: 'app-musteri-detail',
  standalone: true,
  imports: [CommonModule, DatePipe, ReactiveFormsModule],
  templateUrl: './musteri-detail.html',
  styleUrl: './musteri-detail.css',
})
export class MusteriDetail implements OnInit {
  private readonly context = inject(CustomerContextService);
  private readonly musteriService = inject(MusteriService);
  private readonly hesapService = inject(HesapService);
  private readonly hareketService = inject(HesapHareketService);
  private readonly authService = inject(AuthService);
  private readonly formBuilder = inject(FormBuilder);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly customer = this.context.selectedCustomer;
  readonly form = this.formBuilder.nonNullable.group({
    ad: [''],
    soyad: [''],
    cinsiyet: [0],
    firmaUnvani: [''],
    dogumTarihi: [''],
    eposta: ['', Validators.email],
    telefonlar: this.formBuilder.array([this.createPhoneGroup()]),
    il: [''],
    ilce: [''],
    mahalle: [''],
  });

  detay: MusteriDetayResponse | null = null;
  hesaplar: HesapResponse[] = [];
  hareketler: HesapHareketResponse[] = [];
  cinsiyetler: CinsiyetOption[] = [
    { value: 1, label: 'Kadın' },
    { value: 2, label: 'Erkek' },
  ];
  error = '';
  successMessage = '';
  isEditing = false;
  isSubmitting = false;

  ngOnInit(): void {
    this.musteriService.getCinsiyetler().subscribe({
      next: (response) => {
        if (response.length > 0) this.cinsiyetler = response;
      },
    });

    void this.load();
  }

  get telefonlar(): FormArray {
    return this.form.controls.telefonlar;
  }

  get isBireysel(): boolean {
    return this.detay?.musteriTipi === 1;
  }

  async load(): Promise<void> {
    const customer = this.customer();
    if (!customer) return;

    this.error = '';
    this.successMessage = '';

    try {
      const currentCustomer = customer.tcKimlikNo
        ? await firstValueFrom(this.musteriService.getByTckn(customer.tcKimlikNo))
        : { id: customer.id };

      this.detay = await firstValueFrom(this.musteriService.getDetail(currentCustomer.id));
      this.patchForm(this.detay);
      this.hesaplar = await firstValueFrom(this.hesapService.getByMusteriId(currentCustomer.id));

      const hareketListeleri: HesapHareketResponse[][] = await Promise.all(
        this.hesaplar.map((hesap) => firstValueFrom(this.hareketService.getByHesapId(hesap.id))),
      );
      this.hareketler = hareketListeleri
        .flat()
        .sort(
          (a: HesapHareketResponse, b: HesapHareketResponse) =>
            new Date(b.islemTarihi).getTime() - new Date(a.islemTarihi).getTime(),
        )
        .slice(0, 5);
    } catch {
      this.error = 'Müşteri detay bilgileri alınamadı.';
      this.hesaplar = [];
      this.hareketler = [];
    } finally {
      this.cdr.detectChanges();
    }
  }

  startEdit(): void {
    if (!this.detay) return;
    this.patchForm(this.detay);
    this.error = '';
    this.successMessage = '';
    this.isEditing = true;
  }

  cancelEdit(): void {
    if (!this.detay) return;
    this.patchForm(this.detay);
    this.error = '';
    this.successMessage = '';
    this.isEditing = false;
  }

  addPhone(): void {
    this.telefonlar.push(this.createPhoneGroup(false));
  }

  removePhone(index: number): void {
    if (this.telefonlar.length > 1) this.telefonlar.removeAt(index);
  }

  setPrimaryPhone(index: number): void {
    this.telefonlar.controls.forEach((control, currentIndex) =>
      control.get('birincilMi')?.setValue(currentIndex === index),
    );
  }

  async save(): Promise<void> {
    if (!this.detay) return;

    this.error = '';
    this.successMessage = '';
    this.applyConditionalValidation();

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const personel = this.authService.getCurrentUser();
    if (!personel) {
      this.error = 'İşlemi yapan personel bilgisi bulunamadı. Tekrar giriş yapın.';
      return;
    }

    this.isSubmitting = true;

    try {
      await firstValueFrom(
        this.musteriService.update(this.detay.id, this.buildPayload(), personel.id),
      );
      await this.load();

      this.context.setCustomer({
        id: this.detay.id,
        adSoyad: this.getCustomerDisplayName(this.detay),
        tcKimlikNo: this.detay.tckn ?? '',
        musteriNo: this.detay.musteriNo ?? null,
        eposta: this.detay.eposta ?? null,
        aktifMi: this.detay.aktifMi,
      });

      this.successMessage = 'Müşteri bilgileri güncellendi.';
      this.isEditing = false;
    } catch (error: unknown) {
      if (error instanceof TimeoutError || (error as { name?: string })?.name === 'TimeoutError') {
        this.error = 'İşlem zaman aşımına uğradı. Lütfen tekrar deneyin.';
      } else if (error instanceof HttpErrorResponse) {
        this.error =
          typeof error.error === 'string' && error.error.trim()
            ? error.error
            : 'Müşteri güncellenirken bir hata oluştu.';
      } else {
        this.error = 'Müşteri güncellenirken bir hata oluştu.';
      }
    } finally {
      this.isSubmitting = false;
      this.cdr.detectChanges();
    }
  }

  money(v: number, d: number): string {
    return new Intl.NumberFormat('tr-TR', {
      style: 'currency',
      currency: d === 2 ? 'USD' : d === 3 ? 'EUR' : 'TRY',
    }).format(v);
  }

  durum(d: number): string {
    return d === 1 ? 'Aktif' : d === 2 ? 'Pasif' : 'Kapalı';
  }

  private patchForm(detay: MusteriDetayResponse): void {
    this.form.patchValue({
      ad: detay.ad ?? '',
      soyad: detay.soyad ?? '',
      cinsiyet: detay.cinsiyet ?? 0,
      firmaUnvani: detay.firmaUnvani ?? '',
      dogumTarihi: detay.dogumTarihi ? detay.dogumTarihi.slice(0, 10) : '',
      eposta: detay.eposta ?? '',
      il: detay.il ?? '',
      ilce: detay.ilce ?? '',
      mahalle: detay.mahalle ?? '',
    });

    this.telefonlar.clear();
    const telefonlar = detay.telefonlar.length
      ? detay.telefonlar
      : [{ telefonNo: detay.telefonNo ?? '', birincilMi: true }];

    telefonlar.forEach((telefon, index) => {
      this.telefonlar.push(this.createPhoneGroup(index === 0));
      this.telefonlar.at(index).patchValue({
        telefonNo: telefon.telefonNo ?? '',
        birincilMi: telefon.birincilMi ?? index === 0,
      });
    });
  }

  private applyConditionalValidation(): void {
    const ad = this.form.controls.ad;
    const soyad = this.form.controls.soyad;
    const firmaUnvani = this.form.controls.firmaUnvani;
    const cinsiyet = this.form.controls.cinsiyet;

    ad.clearValidators();
    soyad.clearValidators();
    firmaUnvani.clearValidators();
    cinsiyet.clearValidators();

    if (this.isBireysel) {
      ad.setValidators([Validators.required]);
      soyad.setValidators([Validators.required]);
      cinsiyet.setValidators([Validators.min(1)]);
    } else {
      firmaUnvani.setValidators([Validators.required]);
    }

    ad.updateValueAndValidity({ emitEvent: false });
    soyad.updateValueAndValidity({ emitEvent: false });
    firmaUnvani.updateValueAndValidity({ emitEvent: false });
    cinsiyet.updateValueAndValidity({ emitEvent: false });
  }

  private buildPayload(): MusteriUpdateRequest {
    const raw = this.form.getRawValue();

    return {
      ad: this.isBireysel ? this.nullIfEmpty(raw.ad) : null,
      soyad: this.isBireysel ? this.nullIfEmpty(raw.soyad) : null,
      cinsiyet: this.isBireysel && raw.cinsiyet > 0 ? raw.cinsiyet : null,
      firmaUnvani: this.isBireysel ? null : this.nullIfEmpty(raw.firmaUnvani),
      dogumTarihi: this.nullIfEmpty(raw.dogumTarihi),
      eposta: this.nullIfEmpty(raw.eposta),
      telefonNo: null,
      telefonlar: raw.telefonlar
        .map((telefon) => ({
          telefonNo: telefon.telefonNo.trim(),
          birincilMi: telefon.birincilMi,
        }))
        .filter((telefon) => telefon.telefonNo.length > 0),
      il: this.nullIfEmpty(raw.il),
      ilce: this.nullIfEmpty(raw.ilce),
      mahalle: this.nullIfEmpty(raw.mahalle),
    };
  }

  private getCustomerDisplayName(detay: MusteriDetayResponse): string {
    const fullName = `${detay.ad ?? ''} ${detay.soyad ?? ''}`.trim();
    return fullName || detay.firmaUnvani || 'Müşteri';
  }

  private nullIfEmpty(value: string): string | null {
    const trimmed = value.trim();
    return trimmed ? trimmed : null;
  }

  private createPhoneGroup(primary = true) {
    return this.formBuilder.nonNullable.group({
      telefonNo: [''],
      birincilMi: [primary],
    });
  }
}
