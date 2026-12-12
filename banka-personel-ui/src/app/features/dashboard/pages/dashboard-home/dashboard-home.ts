import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectorRef, Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { filter, firstValueFrom, TimeoutError } from 'rxjs';
import { AuthService } from '../../../../core/services/auth';
import {
  CustomerContextService,
  SelectedCustomer,
} from '../../../../core/services/customer-context';
import { DovizIslemResponse, DovizIslemService } from '../../../../core/services/doviz-islem';
import { HesapHareketResponse, HesapHareketService } from '../../../../core/services/hesap-hareket';
import { HesapResponse, HesapService } from '../../../../core/services/hesap';
import { MusteriResponse, MusteriService } from '../../../../core/services/musteri';
import { PersonelService } from '../../../../core/services/personel';
import { SubeResponse, SubeService } from '../../../../core/services/sube';
import { TransferResponse, TransferService } from '../../../../core/services/transfer';

type MenuChild = {
  label: string;
  route: string;
  requiresCustomer?: boolean;
};

type MenuItem = {
  label: string;
  open?: boolean;
  children: MenuChild[];
};

type DashboardStat = {
  label: string;
  value: string;
  note: string;
};

@Component({
  selector: 'app-dashboard-home',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './dashboard-home.html',
  styleUrl: './dashboard-home.css',
})
export class DashboardHome {
  private readonly router = inject(Router);
  private readonly changeDetectorRef = inject(ChangeDetectorRef);
  private readonly destroyRef = inject(DestroyRef);
  private readonly authService = inject(AuthService);
  private readonly customerContext = inject(CustomerContextService);
  private readonly musteriService = inject(MusteriService);
  private readonly subeService = inject(SubeService);
  private readonly hesapService = inject(HesapService);
  private readonly personelService = inject(PersonelService);
  private readonly hesapHareketService = inject(HesapHareketService);
  private readonly transferService = inject(TransferService);
  private readonly dovizIslemService = inject(DovizIslemService);

  tckn = '';
  isSearchingCustomer = false;
  customerSearchError = '';
  isLoadingOverview = true;
  overviewError = '';
  readonly currentUrl = signal(this.router.url);

  dashboardStats: DashboardStat[] = [];
  activeSubeler: SubeResponse[] = [];
  branchSearchTerm = '';
  highlightedMetrics: Array<{ label: string; value: string }> = [];

  readonly selectedCustomer = this.customerContext.selectedCustomer;
  readonly hasCustomer = this.customerContext.hasCustomer;
  readonly currentUser = this.authService.getCurrentUser();
  readonly currentUserName =
    `${this.currentUser?.ad ?? ''} ${this.currentUser?.soyad ?? ''}`.trim() || 'Personel';
  readonly canManage = this.currentUser?.yonetimYetkisiVarMi ?? false;

  menuItems: MenuItem[] = [
    {
      label: 'Müşteri',
      open: true,
      children: [
        { label: 'Yeni Müşteri Oluştur', route: '/dashboard/musteri/yeni' },
        { label: 'Müşteri Bilgileri', route: '/dashboard/musteri/detay', requiresCustomer: true },
      ],
    },
    {
      label: 'Hesap',
      children: [
        { label: 'Hesap Aç', route: '/dashboard/hesap/ac', requiresCustomer: true },
        { label: 'Hesap Listesi', route: '/dashboard/hesap/liste', requiresCustomer: true },
        { label: 'Hesap Hareketleri', route: '/dashboard/hesap/hareket', requiresCustomer: true },
      ],
    },
    {
      label: 'Hesap İşlem',
      children: [
        { label: 'Para Yatır', route: '/dashboard/hesap/islem/yatir', requiresCustomer: true },
        { label: 'Para Çek', route: '/dashboard/hesap/islem/cek', requiresCustomer: true },
      ],
    },
    {
      label: 'Para Transferi',
      children: [
        { label: 'EFT / Havale', route: '/dashboard/transfer/eft-havale', requiresCustomer: true },
        { label: 'Virman', route: '/dashboard/hesap/virman', requiresCustomer: true },
        { label: 'Transfer Geçmişi', route: '/dashboard/transfer/gecmis', requiresCustomer: true },
      ],
    },
    {
      label: 'Döviz',
      children: [
        { label: 'Döviz Al', route: '/dashboard/doviz/al', requiresCustomer: true },
        { label: 'Döviz Sat', route: '/dashboard/doviz/sat', requiresCustomer: true },
      ],
    },
    {
      label: 'Yönetim',
      children: [
        { label: 'Şube Yönetimi', route: '/dashboard/yonetim/subeler' },
        { label: 'Personel Yönetimi', route: '/dashboard/yonetim/personel' },
      ],
    },
  ];

  readonly selectedCustomerText = computed(() => {
    const customer = this.selectedCustomer();
    if (!customer) {
      return 'Müşteri seçilmedi';
    }

    return `${customer.adSoyad} - ${customer.tcKimlikNo}`;
  });

  readonly isOverviewRoute = computed(() => this.currentUrl() === '/dashboard');

  get filteredActiveSubeler(): SubeResponse[] {
    const term = this.branchSearchTerm.trim().toLocaleLowerCase('tr-TR');

    if (!term) {
      return [];
    }

    return this.activeSubeler.filter((sube) =>
      [sube.subeAdi, sube.sehir, sube.ilce].some((value) =>
        value.toLocaleLowerCase('tr-TR').includes(term),
      ),
    );
  }

  constructor() {
    this.router.events
      .pipe(
        filter((event): event is NavigationEnd => event instanceof NavigationEnd),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((event) => {
        this.currentUrl.set(event.urlAfterRedirects);
        if (event.urlAfterRedirects === '/dashboard' && !this.isLoadingOverview) {
          const needsReload = this.dashboardStats.length === 0 || !!this.overviewError;
          if (needsReload) {
            void this.loadOverview();
          }
        } else if (event.urlAfterRedirects !== '/dashboard') {
          this.isLoadingOverview = false;
        }

        this.changeDetectorRef.detectChanges();
      });
  }

  ngOnInit(): void {
    if (this.router.url === '/dashboard') {
      void this.loadOverview();
    } else {
      this.isLoadingOverview = false;
      this.changeDetectorRef.detectChanges();
    }
  }

  toggleMenu(item: MenuItem): void {
    item.open = !item.open;
  }

  async searchCustomerByTckn(): Promise<void> {
    const normalizedTckn = this.tckn.trim();

    if (this.isSearchingCustomer) {
      return;
    }

    if (!/^\d{11}$/.test(normalizedTckn)) {
      this.customerSearchError = 'T.C. Kimlik No 11 haneli olmalıdır.';
      this.customerContext.clearCustomer();
      return;
    }

    this.customerSearchError = '';
    this.isSearchingCustomer = true;

    try {
      const response = await firstValueFrom(this.musteriService.getByTckn(normalizedTckn));
      this.customerContext.setCustomer(this.mapCustomer(response));
    } catch (error: unknown) {
      this.customerContext.clearCustomer();

      const status =
        error instanceof HttpErrorResponse
          ? error.status
          : ((error as { status?: number; error?: { status?: number } })?.status ??
            (error as { error?: { status?: number } })?.error?.status);

      if (error instanceof TimeoutError || (error as { name?: string })?.name === 'TimeoutError') {
        this.customerSearchError = 'Müşteri doğrulama zaman aşımına uğradı.';
        return;
      }

      if (status === 404) {
        this.customerSearchError = 'Bu T.C. kimlik numarasına ait müşteri bulunamadı.';
        return;
      }

      if (status === 503) {
        this.customerSearchError = 'Veritabanı bağlantısı olmadığı için müşteri sorgulanamadı.';
        return;
      }

      if (status === 500) {
        this.customerSearchError = 'Sunucu hatası oluştu. Müşteri servisi şu anda cevap veremiyor.';
        return;
      }

      if (status === 0) {
        this.customerSearchError = 'Sunucuya ulaşılamadı. API bağlantısını kontrol edin.';
        return;
      }

      this.customerSearchError = 'Müşteri doğrulama sırasında bir hata oluştu.';
    } finally {
      this.isSearchingCustomer = false;
      this.changeDetectorRef.detectChanges();
    }
  }

  clearCustomer(): void {
    this.tckn = '';
    this.customerSearchError = '';
    this.customerContext.clearCustomer();

    if (this.router.url === '/dashboard') {
      void this.loadOverview();
      return;
    }

    if (this.router.url !== '/dashboard') {
      void this.router.navigateByUrl('/dashboard');
    }
  }

  goDashboard(): void {
    if (this.router.url === '/dashboard') {
      void this.loadOverview();
      return;
    }

    void this.router.navigateByUrl('/dashboard');
  }

  logout(): void {
    this.clearCustomer();
    this.authService.logout();
    void this.router.navigateByUrl('/login');
  }

  canOpen(item: MenuChild): boolean {
    return !item.requiresCustomer || this.hasCustomer();
  }

  private async loadOverview(): Promise<void> {
    this.isLoadingOverview = true;
    this.overviewError = '';

    try {
      const [musteriler, subeler, hesaplar, personeller, hesapHareketleri, transferler, dovizIslemleri] = await Promise.all([
        firstValueFrom(this.musteriService.getAll()),
        firstValueFrom(this.subeService.getAll()),
        firstValueFrom(this.hesapService.getAll()),
        firstValueFrom(this.personelService.getAll()),
        firstValueFrom(this.hesapHareketService.getAll()),
        firstValueFrom(this.transferService.getAll()),
        firstValueFrom(this.dovizIslemService.getAll()),
      ]);

      const aktifMusteriler = musteriler.filter((m) => m.aktifMi);
      const aktifSubeler = subeler.filter((s) => s.aktifMi);
      const aktifHesaplar = hesaplar.filter((h) => h.hesapDurumu === 1);
      const aktifPersoneller = personeller.filter((p) => p.aktifMi);
      const bireyselMusteriler = musteriler.filter((m) => m.musteriTipi === 1).length;
      const kurumsalMusteriler = musteriler.filter((m) => m.musteriTipi === 2).length;
      const toplamBakiye = aktifHesaplar.reduce((sum, hesap) => sum + hesap.bakiye, 0);
      const selectedBranch = subeler.find((s) => s.id === this.currentUser?.subeId) ?? null;
      const bugunkuToplamIslem = this.getTodayOperationCount(
        hesapHareketleri,
        transferler,
        dovizIslemleri,
      );

      this.activeSubeler = aktifSubeler;
      this.dashboardStats = [
        {
          label: 'Toplam Müşteri',
          value: musteriler.length.toString(),
          note: `${aktifMusteriler.length} aktif müşteri`,
        },
        {
          label: 'Aktif Şube',
          value: aktifSubeler.length.toString(),
          note: `${subeler.length} şube içinde hizmette`,
        },
        {
          label: 'Toplam Personel',
          value: personeller.length.toString(),
          note: `${aktifPersoneller.length} aktif personel`,
        },
        {
          label: 'Açık Hesap',
          value: aktifHesaplar.length.toString(),
          note: `${hesaplar.length} hesap kaydı üzerinden`,
        },
        {
          label: 'Toplam Bakiye',
          value: this.formatMoney(toplamBakiye),
          note: 'Aktif hesapların toplam bakiyesi',
        },
        {
          label: 'Toplam Yapılan İşlem',
          value: bugunkuToplamIslem.toString(),
          note: 'Bugün yapılan para, transfer, virman ve döviz işlemleri',
        },
      ];

      this.highlightedMetrics = [
        {
          label: 'Bireysel Müşteri',
          value: bireyselMusteriler.toString(),
        },
        {
          label: 'Kurumsal Müşteri',
          value: kurumsalMusteriler.toString(),
        },
        {
          label: 'Çalıştığınız Şube',
          value: selectedBranch ? `${selectedBranch.subeAdi} / ${selectedBranch.sehir}` : 'Bulunamadı',
        },
      ];

    } catch {
      this.overviewError = 'Dashboard özet bilgileri şu anda yüklenemedi.';
      this.dashboardStats = [];
      this.activeSubeler = [];
      this.highlightedMetrics = [];
    } finally {
      this.isLoadingOverview = false;
      this.changeDetectorRef.detectChanges();
    }
  }

  private formatMoney(value: number): string {
    return new Intl.NumberFormat('tr-TR', {
      style: 'currency',
      currency: 'TRY',
      maximumFractionDigits: 0,
    }).format(value);
  }

  private getTodayOperationCount(
    hesapHareketleri: HesapHareketResponse[],
    transferler: TransferResponse[],
    dovizIslemleri: DovizIslemResponse[],
  ): number {
    const paraYatirmaVeCekmeSayisi = hesapHareketleri.filter(
      (hareket) =>
        this.isToday(hareket.islemTarihi) &&
        (hareket.islemTipi === 'ParaYatirma' || hareket.islemTipi === 'ParaCekme'),
    ).length;

    const bugunkuVirmanSayisi = hesapHareketleri.filter(
      (hareket) => this.isToday(hareket.islemTarihi) && hareket.islemTipi === 'TransferGiden',
    ).length;

    const bugunkuTransferSayisi = transferler.filter((transfer) =>
      this.isToday(transfer.islemTarihi),
    ).length;

    const bugunkuDovizSayisi = dovizIslemleri.filter((islem) => this.isToday(islem.islemTarihi)).length;

    return (
      paraYatirmaVeCekmeSayisi +
      bugunkuVirmanSayisi +
      bugunkuTransferSayisi +
      bugunkuDovizSayisi
    );
  }

  private isToday(dateValue: string): boolean {
    const date = new Date(dateValue);
    const now = new Date();

    return (
      date.getFullYear() === now.getFullYear() &&
      date.getMonth() === now.getMonth() &&
      date.getDate() === now.getDate()
    );
  }

  private mapCustomer(response: MusteriResponse): SelectedCustomer {
    const adSoyad = `${response.ad ?? ''} ${response.soyad ?? ''}`.trim();

    return {
      id: response.id,
      adSoyad: adSoyad || response.firmaUnvani || 'İsimsiz Müşteri',
      tcKimlikNo: response.tckn ?? '',
      musteriNo: response.musteriNo ?? null,
      eposta: response.eposta ?? null,
      aktifMi: response.aktifMi,
    };
  }
}
