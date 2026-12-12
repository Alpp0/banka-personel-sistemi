import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit, effect, inject } from '@angular/core';
import { TimeoutError, firstValueFrom } from 'rxjs';
import { CustomerContextService } from '../../../../core/services/customer-context';
import { HesapResponse, HesapService } from '../../../../core/services/hesap';

@Component({
  selector: 'app-hesap-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './hesap-list.html',
  styleUrl: './hesap-list.css',
})
export class HesapList implements OnInit {
  private readonly customerContext = inject(CustomerContextService);
  private readonly hesapService = inject(HesapService);
  private readonly cdr = inject(ChangeDetectorRef);
  private activeLoadRequestId = 0;

  readonly selectedCustomer = this.customerContext.selectedCustomer;

  accounts: HesapResponse[] = [];
  isLoading = false;
  deletingAccountId: number | null = null;
  deactivatingAccountId: number | null = null;
  activatingAccountId: number | null = null;
  errorMessage = '';
  successMessage = '';

  private readonly customerSelectionEffect = effect(() => {
    const customer = this.selectedCustomer();

    if (!customer) {
      this.activeLoadRequestId++;
      this.accounts = [];
      this.isLoading = false;
      this.errorMessage = 'Hesapları listelemek için önce müşteri seçilmelidir.';
      this.cdr.detectChanges();
      return;
    }

    void this.loadAccounts(customer.id);
  });

  ngOnInit(): void {
    if (!this.selectedCustomer()) {
      this.accounts = [];
      this.errorMessage = 'Hesapları listelemek için önce müşteri seçilmelidir.';
    }
  }

  refreshAccounts(): void {
    const customer = this.selectedCustomer();

    if (!customer) {
      this.accounts = [];
      this.errorMessage = 'Hesapları listelemek için önce müşteri seçilmelidir.';
      return;
    }

    void this.loadAccounts(customer.id);
  }

  async deleteAccount(account: HesapResponse): Promise<void> {
    const confirmed = window.confirm(
      `${account.hesapNo} numaralı hesabı kalıcı olarak silmek istediğinize emin misiniz?`,
    );

    if (!confirmed) {
      return;
    }

    this.deletingAccountId = account.id;
    this.errorMessage = '';
    this.successMessage = '';
    this.cdr.detectChanges();

    try {
      await firstValueFrom(this.hesapService.delete(account.id));
      this.accounts = this.accounts.filter((item) => item.id !== account.id);
      this.successMessage = 'Hesap başarıyla silindi.';
    } catch (error: unknown) {
      if (error instanceof TimeoutError || (error as { name?: string })?.name === 'TimeoutError') {
        this.errorMessage = 'Hesap silme işlemi zaman aşımına uğradı.';
      } else if (error instanceof HttpErrorResponse) {
        if (error.status === 404) {
          this.errorMessage = 'Silinmek istenen hesap bulunamadı.';
        } else if (error.status === 409) {
          this.errorMessage = typeof error.error === 'string'
            ? error.error
            : 'Bu hesap silinemez.';
        } else if (error.status === 0) {
          this.errorMessage = 'Sunucuya ulaşılamadı. API çalışıyor mu kontrol edin.';
        } else {
          this.errorMessage = 'Hesap silinirken beklenmeyen bir hata oluştu.';
        }
      } else {
        this.errorMessage = 'Hesap silinirken beklenmeyen bir hata oluştu.';
      }
    } finally {
      this.deletingAccountId = null;
      this.cdr.detectChanges();
    }
  }

  async deactivateAccount(account: HesapResponse): Promise<void> {
    const confirmed = window.confirm(
      `${account.hesapNo} numaralı hesabı pasife almak istediğinize emin misiniz?`,
    );

    if (!confirmed) {
      return;
    }

    this.deactivatingAccountId = account.id;
    this.errorMessage = '';
    this.successMessage = '';
    this.cdr.detectChanges();

    try {
      await firstValueFrom(this.hesapService.deactivate(account.id));
      this.accounts = this.accounts.map((item) =>
        item.id === account.id
          ? { ...item, hesapDurumu: 2, kapanisTarihi: new Date().toISOString() }
          : item,
      );
      this.successMessage = 'Hesap pasife alındı.';
    } catch (error: unknown) {
      if (error instanceof TimeoutError || (error as { name?: string })?.name === 'TimeoutError') {
        this.errorMessage = 'Hesabı pasife alma işlemi zaman aşımına uğradı.';
      } else if (error instanceof HttpErrorResponse && error.status === 404) {
        this.errorMessage = 'Pasife alınmak istenen hesap bulunamadı.';
      } else if (error instanceof HttpErrorResponse && error.status === 0) {
        this.errorMessage = 'Sunucuya ulaşılamadı. API çalışıyor mu kontrol edin.';
      } else {
        this.errorMessage = 'Hesap pasife alınırken beklenmeyen bir hata oluştu.';
      }
    } finally {
      this.deactivatingAccountId = null;
      this.cdr.detectChanges();
    }
  }

  async activateAccount(account: HesapResponse): Promise<void> {
    const confirmed = window.confirm(
      `${account.hesapNo} numaralı hesabı tekrar aktife almak istediğinize emin misiniz?`,
    );

    if (!confirmed) {
      return;
    }

    this.activatingAccountId = account.id;
    this.errorMessage = '';
    this.successMessage = '';
    this.cdr.detectChanges();

    try {
      await firstValueFrom(this.hesapService.activate(account.id));
      this.accounts = this.accounts.map((item) =>
        item.id === account.id
          ? { ...item, hesapDurumu: 1, kapanisTarihi: null }
          : item,
      );
      this.successMessage = 'Hesap tekrar aktife alındı.';
    } catch (error: unknown) {
      if (error instanceof TimeoutError || (error as { name?: string })?.name === 'TimeoutError') {
        this.errorMessage = 'Hesabı aktife alma işlemi zaman aşımına uğradı.';
      } else if (error instanceof HttpErrorResponse && error.status === 404) {
        this.errorMessage = 'Aktife alınmak istenen hesap bulunamadı.';
      } else if (error instanceof HttpErrorResponse && error.status === 0) {
        this.errorMessage = 'Sunucuya ulaşılamadı. API çalışıyor mu kontrol edin.';
      } else {
        this.errorMessage = 'Hesap aktife alınırken beklenmeyen bir hata oluştu.';
      }
    } finally {
      this.activatingAccountId = null;
      this.cdr.detectChanges();
    }
  }

  async loadAccounts(customerId: number): Promise<void> {
    const requestId = ++this.activeLoadRequestId;

    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';
    this.cdr.detectChanges();

    try {
      const accounts = await firstValueFrom(this.hesapService.getByMusteriId(customerId));

      if (requestId !== this.activeLoadRequestId) {
        return;
      }

      this.accounts = accounts;
    } catch (error: unknown) {
      if (requestId !== this.activeLoadRequestId) {
        return;
      }

      this.accounts = [];

      if (error instanceof TimeoutError || (error as { name?: string })?.name === 'TimeoutError') {
        this.errorMessage = 'Hesap listesi zaman aşımına uğradı.';
      } else if (error instanceof HttpErrorResponse) {
        if (error.status === 404) {
          this.errorMessage = 'Seçili müşteriye ait hesap bulunamadı.';
        } else if (error.status === 0) {
          this.errorMessage = 'Sunucuya ulaşılamadı. API çalışıyor mu kontrol edin.';
        } else {
          this.errorMessage = 'Hesap listesi alınırken beklenmeyen bir hata oluştu.';
        }
      } else {
        this.errorMessage = 'Hesap listesi alınırken beklenmeyen bir hata oluştu.';
      }
    } finally {
      if (requestId !== this.activeLoadRequestId) {
        return;
      }

      this.isLoading = false;
      this.cdr.detectChanges();
    }
  }

  getHesapTipiLabel(value: number): string {
    const labels: Record<number, string> = {
      1: 'Vadesiz',
      2: 'Vadeli',
      3: 'Yatırım',
    };

    return labels[value] ?? `Tip ${value}`;
  }

  getDovizLabel(value: number): string {
    const labels: Record<number, string> = {
      1: 'TRY',
      2: 'USD',
      3: 'EUR',
    };

    return labels[value] ?? `Doviz ${value}`;
  }

  getDurumLabel(value: number): string {
    const labels: Record<number, string> = {
      1: 'Aktif',
      2: 'Pasif',
      3: 'Kapalı',
      4: 'Blokeli',
    };

    return labels[value] ?? `Durum ${value}`;
  }

  formatMoney(value: number, doviz: number): string {
    return new Intl.NumberFormat('tr-TR', {
      style: 'currency',
      currency: this.getDovizLabel(doviz),
    }).format(value);
  }

  formatDate(value: string | null | undefined): string {
    if (!value) {
      return '-';
    }

    return new Intl.DateTimeFormat('tr-TR').format(new Date(value));
  }
}
