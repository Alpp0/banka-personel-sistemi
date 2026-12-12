import { CommonModule, DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { CustomerContextService } from '../../../../core/services/customer-context';
import { HesapHareketResponse, HesapHareketService } from '../../../../core/services/hesap-hareket';
import { HesapResponse, HesapService } from '../../../../core/services/hesap';
import { MusteriService } from '../../../../core/services/musteri';

@Component({
  selector: 'app-hesap-hareket',
  standalone: true,
  imports: [CommonModule, FormsModule, DatePipe],
  templateUrl: './hesap-hareket.html',
  styleUrl: './hesap-hareket.css',
})
export class HesapHareket implements OnInit {
  private readonly customerContext = inject(CustomerContextService);
  private readonly hesapService = inject(HesapService);
  private readonly hareketService = inject(HesapHareketService);
  private readonly musteriService = inject(MusteriService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly customer = this.customerContext.selectedCustomer;
  hesaplar: HesapResponse[] = [];
  hareketler: HesapHareketResponse[] = [];
  hesapId = 0;
  baslangic = '';
  bitis = '';
  error = '';

  ngOnInit(): void {
    void this.loadAccounts();
  }

  async loadAccounts(): Promise<void> {
    const customer = this.customer();
    if (!customer) return;

    this.error = '';
    try {
      const musteri = await firstValueFrom(this.musteriService.getByTckn(customer.tcKimlikNo));
      this.hesaplar = await firstValueFrom(this.hesapService.getByMusteriId(musteri.id));
      this.hesapId = this.hesaplar[0]?.id ?? 0;
      await this.load();
    } catch {
      this.hesaplar = [];
      this.hareketler = [];
      this.error = 'Hesap hareketleri alınamadı.';
    } finally {
      this.cdr.detectChanges();
    }
  }

  async load(): Promise<void> {
    if (!this.hesapId) {
      this.hareketler = [];
      return;
    }

    this.error = '';
    try {
      this.hareketler = await firstValueFrom(this.hareketService.getByHesapId(this.hesapId));
    } catch {
      this.hareketler = [];
      this.error = 'Hesap hareketleri alınamadı.';
    } finally {
      this.cdr.detectChanges();
    }
  }

  get filtered(): HesapHareketResponse[] {
    return this.hareketler
      .filter(
        (x) =>
          (!this.baslangic || x.islemTarihi >= this.baslangic) &&
          (!this.bitis || x.islemTarihi <= `${this.bitis}T23:59:59`),
      )
      .slice(0, 10);
  }
}
