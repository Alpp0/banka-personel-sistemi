import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../../../core/services/auth';
import { CustomerContextService } from '../../../../core/services/customer-context';
import { DovizIslemService, DovizKurResponse } from '../../../../core/services/doviz-islem';
import { HesapResponse, HesapService } from '../../../../core/services/hesap';

type OperationMode = 'al' | 'sat';

@Component({ selector: 'app-doviz-islem', standalone: true, imports: [CommonModule, ReactiveFormsModule], templateUrl: './doviz-islem.html', styleUrl: './doviz-islem.css' })
export class DovizIslem implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly hesapService = inject(HesapService);
  private readonly dovizService = inject(DovizIslemService);
  private readonly customer = inject(CustomerContextService);
  private readonly auth = inject(AuthService);
  private readonly cdr = inject(ChangeDetectorRef);
  readonly selectedCustomer = this.customer.selectedCustomer;
  readonly mode = (this.route.snapshot.data['operationMode'] as OperationMode) ?? 'al';
  readonly form = this.fb.nonNullable.group({ kaynakHesapId: [0, Validators.min(1)], hedefHesapId: [0, Validators.min(1)], tutar: [0, Validators.min(0.01)] });
  hesaplar: HesapResponse[] = [];
  isLoading = false;
  isSubmitting = false;
  errorMessage = '';
  successMessage = '';
  rates: DovizKurResponse | null = null;

  ngOnInit(): void { void this.loadAccounts(); }
  get title(): string { return this.mode === 'al' ? 'Döviz Al' : 'Döviz Sat'; }
  get currencyAccounts(): HesapResponse[] { return this.hesaplar.filter(x => x.doviz === 2 || x.doviz === 3); }
  get tlAccounts(): HesapResponse[] { return this.hesaplar.filter(x => x.doviz === 1); }
  get sourceAccounts(): HesapResponse[] { return this.mode === 'al' ? this.tlAccounts : this.currencyAccounts; }
  get targetAccounts(): HesapResponse[] { return this.mode === 'al' ? this.currencyAccounts : this.tlAccounts; }
  get selectedSource(): HesapResponse | undefined { return this.hesaplar.find(x => x.id === this.form.controls.kaynakHesapId.value); }
  get selectedTarget(): HesapResponse | undefined { return this.hesaplar.find(x => x.id === this.form.controls.hedefHesapId.value); }
  get kur(): number { const doviz = this.mode === 'al' ? this.selectedTarget?.doviz : this.selectedSource?.doviz; if (!this.rates || !doviz) return 0; return doviz === 2 ? (this.mode === 'al' ? this.rates.usdSatis : this.rates.usdAlis) : (this.mode === 'al' ? this.rates.eurSatis : this.rates.eurAlis); }
  get hedefTutar(): number { const tutar = this.form.controls.tutar.value; return this.mode === 'al' ? tutar / this.kur : tutar * this.kur; }
  get kaynakSonrasi(): number { return (this.selectedSource?.bakiye ?? 0) - this.form.controls.tutar.value; }
  get hedefSonrasi(): number { return (this.selectedTarget?.bakiye ?? 0) + this.hedefTutar; }

  async loadAccounts(): Promise<void> {
    const customer = this.selectedCustomer();
    if (!customer) { this.errorMessage = 'Döviz işlemi için önce müşteri seçilmelidir.'; return; }
    this.isLoading = true; this.errorMessage = '';
    try { this.rates = await firstValueFrom(this.dovizService.getRates()); this.hesaplar = (await firstValueFrom(this.hesapService.getByMusteriId(customer.id))).filter(x => x.hesapDurumu === 1); this.selectDefaults(); }
    catch { this.errorMessage = 'Hesaplar alınamadı.'; }
    finally { this.isLoading = false; this.cdr.detectChanges(); }
  }
  selectDefaults(): void {
    if (!this.sourceAccounts.some(x => x.id === this.form.controls.kaynakHesapId.value)) this.form.controls.kaynakHesapId.setValue(this.sourceAccounts[0]?.id ?? 0);
    if (!this.targetAccounts.some(x => x.id === this.form.controls.hedefHesapId.value)) this.form.controls.hedefHesapId.setValue(this.targetAccounts[0]?.id ?? 0);
  }
  async submit(): Promise<void> {
    const customer = this.selectedCustomer(), user = this.auth.getCurrentUser(), source = this.selectedSource, target = this.selectedTarget;
    this.errorMessage = ''; this.successMessage = '';
    if (!customer || !user || !source || !target || this.form.invalid || !this.kur) { this.errorMessage = 'Kaynak, hedef hesap ve tutar bilgilerini kontrol edin.'; return; }
    if (source.id === target.id) { this.errorMessage = 'Kaynak ve hedef hesap aynı olamaz.'; return; }
    if (source.bakiye < this.form.controls.tutar.value) { this.errorMessage = 'Kaynak hesap bakiyesi yetersiz.'; return; }
    this.isSubmitting = true;
    try {
      await firstValueFrom(this.dovizService.execute(this.mode, { musteriId: customer.id, kaynakHesapId: source.id, hedefHesapId: target.id, islemTipi: this.mode === 'al' ? 1 : 2, kaynakDoviz: source.doviz, hedefDoviz: target.doviz, kur: this.kur, kaynakTutar: this.form.controls.tutar.value, hedefTutar: this.hedefTutar }, user.id));
      this.successMessage = `${this.title} işlemi başarıyla tamamlandı.`; this.form.controls.tutar.setValue(0); await this.loadAccounts();
    } catch (error: unknown) { this.errorMessage = error instanceof HttpErrorResponse && typeof error.error === 'string' ? error.error : 'Döviz işlemi tamamlanamadı.'; }
    finally { this.isSubmitting = false; this.cdr.detectChanges(); }
  }
  label(doviz: number): string { return doviz === 2 ? 'USD' : doviz === 3 ? 'EUR' : 'TL'; }
  money(value: number, doviz: number): string { return new Intl.NumberFormat('tr-TR', { style: 'currency', currency: doviz === 2 ? 'USD' : doviz === 3 ? 'EUR' : 'TRY' }).format(value); }
}
