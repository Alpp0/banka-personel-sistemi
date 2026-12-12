import { CommonModule, DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { CustomerContextService } from '../../../../core/services/customer-context';
import { HesapResponse, HesapService } from '../../../../core/services/hesap';
import { TransferResponse, TransferService } from '../../../../core/services/transfer';

@Component({
  selector: 'app-transfer-gecmisi',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, DatePipe],
  templateUrl: './transfer-gecmisi.html',
  styleUrl: './transfer-gecmisi.css',
})
export class TransferGecmisi implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly customer = inject(CustomerContextService);
  private readonly hesapService = inject(HesapService);
  private readonly transferService = inject(TransferService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly selectedCustomer = this.customer.selectedCustomer;
  readonly form = this.fb.nonNullable.group({ hesapId: [0] });
  hesaplar: HesapResponse[] = [];
  transferler: TransferResponse[] = [];
  selectedTransfer: TransferResponse | null = null;
  isLoading = false;
  errorMessage = '';

  ngOnInit(): void { void this.loadAccounts(); }

  async loadAccounts(): Promise<void> {
    const customer = this.selectedCustomer();
    if (!customer) { this.errorMessage = 'Transfer geçmişi için önce müşteri seçilmelidir.'; return; }
    this.isLoading = true;
    this.errorMessage = '';
    try {
      this.hesaplar = await firstValueFrom(this.hesapService.getByMusteriId(customer.id));
      if (this.hesaplar[0]) {
        this.form.patchValue({ hesapId: this.hesaplar[0].id });
        await this.loadTransfers();
      }
    } catch {
      this.errorMessage = 'Hesaplar veya transfer geçmişi alınamadı.';
    } finally { this.isLoading = false; this.cdr.detectChanges(); }
  }

  async loadTransfers(): Promise<void> {
    const hesapId = this.form.controls.hesapId.value;
    if (!hesapId) { this.transferler = []; return; }
    this.isLoading = true;
    this.errorMessage = '';
    try {
      this.transferler = (await firstValueFrom(this.transferService.getByHesapId(hesapId)))
        .sort((a, b) => new Date(b.islemTarihi).getTime() - new Date(a.islemTarihi).getTime())
        .slice(0, 10);
    } catch { this.errorMessage = 'Transfer geçmişi alınamadı.'; }
    finally { this.isLoading = false; this.cdr.detectChanges(); }
  }

  isOutgoing(transfer: TransferResponse): boolean { return transfer.gonderenHesapId === this.form.controls.hesapId.value; }
  showDetails(transfer: TransferResponse): void { this.selectedTransfer = transfer; }
  closeDetails(): void { this.selectedTransfer = null; }
  formatMoney(value: number): string { return new Intl.NumberFormat('tr-TR', { style: 'currency', currency: 'TRY' }).format(value); }
}
