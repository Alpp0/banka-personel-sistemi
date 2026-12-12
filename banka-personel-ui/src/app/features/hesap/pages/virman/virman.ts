import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../../../core/services/auth';
import { CustomerContextService } from '../../../../core/services/customer-context';
import { HesapHareketService } from '../../../../core/services/hesap-hareket';
import { HesapResponse, HesapService } from '../../../../core/services/hesap';
@Component({
  selector: 'app-virman',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './virman.html',
  styleUrl: './virman.css',
})
export class Virman implements OnInit {
  private fb = inject(FormBuilder);
  private c = inject(CustomerContextService);
  private hs = inject(HesapService);
  private h = inject(HesapHareketService);
  private auth = inject(AuthService);
  readonly f = this.fb.nonNullable.group({
    kaynakHesapId: [0, Validators.min(1)],
    hedefHesapId: [0, Validators.min(1)],
    tutar: [0, Validators.min(0.01)],
    aciklama: [''],
  });
  hesaplar: HesapResponse[] = [];
  error = '';
  success = '';
  ngOnInit() {
    void this.load();
  }
  async load() {
    const c = this.c.selectedCustomer();
    if (!c) return;
    this.hesaplar = (await firstValueFrom(this.hs.getByMusteriId(c.id))).filter(
      (x) => x.hesapDurumu === 1,
    );
    this.f.patchValue({
      kaynakHesapId: this.hesaplar[0]?.id ?? 0,
      hedefHesapId: this.hesaplar[1]?.id ?? 0,
    });
  }
  async submit() {
    const u = this.auth.getCurrentUser(),
      v = this.f.getRawValue();
    this.error = '';
    this.success = '';
    if (!u || this.f.invalid) {
      this.error = 'Bilgileri kontrol edin.';
      return;
    }
    try {
      await firstValueFrom(this.h.virman({ ...v, aciklama: v.aciklama || null }, u.id));
      this.success = 'Virman işlemi başarılı.';
      this.f.patchValue({ tutar: 0, aciklama: '' });
      await this.load();
    } catch (e: any) {
      this.error = typeof e?.error === 'string' ? e.error : 'Virman işlemi yapılamadı.';
    }
  }
}
