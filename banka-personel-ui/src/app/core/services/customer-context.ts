import { Injectable, signal, computed } from '@angular/core';

export interface SelectedCustomer {
  id: number;
  adSoyad: string;
  tcKimlikNo: string;
  musteriNo?: string | null;
  eposta?: string | null;
  aktifMi?: boolean;
}

@Injectable({
  providedIn: 'root',
})
export class CustomerContextService {
  private readonly selectedCustomerState = signal<SelectedCustomer | null>(null);

  readonly selectedCustomer = computed(() => this.selectedCustomerState());
  readonly hasCustomer = computed(() => this.selectedCustomerState() !== null);

  setCustomer(customer: SelectedCustomer | null): void {
    this.selectedCustomerState.set(customer);
  }

  clearCustomer(): void {
    this.selectedCustomerState.set(null);
  }
}
