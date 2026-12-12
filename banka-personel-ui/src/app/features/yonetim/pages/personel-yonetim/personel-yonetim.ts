import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs/operators';
import { AuthService } from '../../../../core/services/auth';
import {
  PersonelCreateRequest,
  PersonelListItem,
  PersonelService,
} from '../../../../core/services/personel';
import { SubeResponse, SubeService } from '../../../../core/services/sube';
import { UnvanResponse, UnvanService } from '../../../../core/services/unvan';

@Component({
  selector: 'app-personel-yonetim',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './personel-yonetim.html',
  styleUrl: './personel-yonetim.css',
})
export class PersonelYonetim {
  private readonly formBuilder = inject(FormBuilder);
  private readonly changeDetectorRef = inject(ChangeDetectorRef);
  private readonly personelService = inject(PersonelService);
  private readonly subeService = inject(SubeService);
  private readonly unvanService = inject(UnvanService);
  private readonly authService = inject(AuthService);

  readonly currentUser = this.authService.getCurrentUser();
  readonly canManage = this.currentUser?.yonetimYetkisiVarMi ?? false;

  readonly form = this.formBuilder.nonNullable.group({
    tckn: ['', [Validators.required, Validators.pattern(/^\d{11}$/)]],
    ad: ['', [Validators.required]],
    soyad: ['', [Validators.required]],
    telefon: ['', [Validators.required]],
    eposta: ['', [Validators.required, Validators.email]],
    unvanId: [0, [Validators.min(1)]],
    cinsiyet: ['Erkek', [Validators.required]],
    subeId: [0, [Validators.min(1)]],
    sifre: ['', [Validators.required, Validators.minLength(6), Validators.maxLength(6)]],
  });

  personeller: PersonelListItem[] = [];
  subeler: SubeResponse[] = [];
  unvanlar: UnvanResponse[] = [];
  errorMessage = '';
  successMessage = '';
  isSubmitting = false;
  isLoading = true;
  isLoadingSubeler = true;
  isLoadingUnvanlar = true;
  actionMessage = '';
  processingPersonelId: number | null = null;

  ngOnInit(): void {
    this.loadData();
  }

  submit(): void {
    if (!this.canManage || !this.currentUser) {
      this.errorMessage = 'Bu ekran sadece yönetim yetkisi olan personel için kullanılabilir.';
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';
    this.actionMessage = '';

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;
    const payload = this.form.getRawValue() as PersonelCreateRequest;

    this.personelService
      .create(payload, this.currentUser.id)
      .pipe(finalize(() => (this.isSubmitting = false)))
      .subscribe({
        next: (response) => {
          this.personeller = [...this.personeller, response].sort((a, b) => a.id - b.id);
          this.form.reset({
            tckn: '',
            ad: '',
            soyad: '',
            telefon: '',
            eposta: '',
            unvanId: 0,
            cinsiyet: 'Erkek',
            subeId: 0,
            sifre: '',
          });
          this.successMessage = 'Personel başarıyla oluşturuldu.';
          this.changeDetectorRef.detectChanges();
        },
        error: (error) => {
          this.errorMessage = this.resolveError(error, 'Personel oluşturulurken bir hata oluştu.');
          this.changeDetectorRef.detectChanges();
        },
      });
  }

  deletePersonel(personel: PersonelListItem): void {
    if (!this.canManage || !this.currentUser) {
      this.errorMessage = 'Bu işlem için yönetim yetkisi gerekiyor.';
      return;
    }

    const confirmed = window.confirm(
      `${personel.ad} ${personel.soyad} personelini pasif duruma almak istiyor musunuz?`,
    );

    if (!confirmed) {
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';
    this.actionMessage = '';
    this.processingPersonelId = personel.id;

    this.personelService
      .delete(personel.id, this.currentUser.id)
      .pipe(finalize(() => (this.processingPersonelId = null)))
      .subscribe({
        next: () => {
          this.personeller = this.personeller.map((item) =>
            item.id === personel.id ? { ...item, aktifMi: false } : item,
          );
          this.successMessage = `${personel.ad} ${personel.soyad} pasif duruma alındı.`;
          this.actionMessage = 'Personel başarıyla pasif duruma alındı.';
          this.changeDetectorRef.detectChanges();
        },
        error: (error) => {
          this.errorMessage = this.resolveError(error, 'Personel silinirken bir hata oluştu.');
          this.changeDetectorRef.detectChanges();
        },
      });
  }

  activatePersonel(personel: PersonelListItem): void {
    if (!this.canManage || !this.currentUser) {
      this.errorMessage = 'Bu işlem için yönetim yetkisi gerekiyor.';
      return;
    }

    const confirmed = window.confirm(
      `${personel.ad} ${personel.soyad} personelini tekrar aktif etmek istiyor musunuz?`,
    );

    if (!confirmed) {
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';
    this.actionMessage = '';
    this.processingPersonelId = personel.id;

    this.personelService
      .activate(personel.id, this.currentUser.id)
      .pipe(finalize(() => (this.processingPersonelId = null)))
      .subscribe({
        next: () => {
          this.personeller = this.personeller.map((item) =>
            item.id === personel.id ? { ...item, aktifMi: true } : item,
          );
          this.successMessage = `${personel.ad} ${personel.soyad} tekrar aktif edildi.`;
          this.actionMessage = 'Personel başarıyla tekrar aktif edildi.';
          this.changeDetectorRef.detectChanges();
        },
        error: (error) => {
          this.errorMessage = this.resolveError(error, 'Personel aktif edilirken bir hata oluştu.');
          this.changeDetectorRef.detectChanges();
        },
      });
  }

  hardDeletePersonel(personel: PersonelListItem): void {
    if (!this.canManage || !this.currentUser) {
      this.errorMessage = 'Bu işlem için yönetim yetkisi gerekiyor.';
      return;
    }

    if (personel.aktifMi) {
      this.errorMessage = 'Kalıcı silme için personeli önce pasif duruma almalısınız.';
      this.successMessage = '';
      this.actionMessage = '';
      return;
    }

    const confirmed = window.confirm(
      `${personel.ad} ${personel.soyad} personelini kalıcı olarak silmek istiyor musunuz? Bu işlem geri alınamaz.`,
    );

    if (!confirmed) {
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';
    this.actionMessage = '';
    this.processingPersonelId = personel.id;

    this.personelService
      .hardDelete(personel.id, this.currentUser.id)
      .pipe(finalize(() => (this.processingPersonelId = null)))
      .subscribe({
        next: () => {
          this.personeller = this.personeller.filter((item) => item.id !== personel.id);
          this.successMessage = `${personel.ad} ${personel.soyad} kalıcı olarak silindi.`;
          this.actionMessage = 'Personel başarıyla kalıcı olarak silindi.';
          this.changeDetectorRef.detectChanges();
        },
        error: (error) => {
          this.errorMessage = this.resolveError(error, 'Personel kalıcı silinirken bir hata oluştu.');
          this.changeDetectorRef.detectChanges();
        },
      });
  }

  private loadData(): void {
    this.isLoading = true;
    this.errorMessage = '';

    let completedRequests = 0;
    const finalizeRequest = () => {
      completedRequests += 1;
      if (completedRequests === 3) {
        this.isLoading = false;
      }

      this.changeDetectorRef.detectChanges();
    };

    this.personelService
      .getAll()
      .pipe(finalize(finalizeRequest))
      .subscribe({
        next: (personeller) => {
          this.personeller = personeller;
          this.changeDetectorRef.detectChanges();
        },
        error: (error) => {
          this.errorMessage = this.resolveError(error, 'Personel listesi yüklenemedi.');
          this.changeDetectorRef.detectChanges();
          this.retryLoadData();
        },
      });

    this.subeService
      .getAll()
      .pipe(
        finalize(() => {
          this.isLoadingSubeler = false;
          finalizeRequest();
        }),
      )
      .subscribe({
        next: (subeler) => {
          this.subeler = subeler.filter((x) => x.aktifMi).sort((a, b) => a.subeKodu.localeCompare(b.subeKodu));
          this.changeDetectorRef.detectChanges();
        },
        error: (error) => {
          this.errorMessage = this.resolveError(error, 'Şube listesi yüklenemedi.');
          this.changeDetectorRef.detectChanges();
          this.retryLoadData();
        },
      });

    this.unvanService
      .getAll()
      .pipe(
        finalize(() => {
          this.isLoadingUnvanlar = false;
          finalizeRequest();
        }),
      )
      .subscribe({
        next: (unvanlar) => {
          this.unvanlar = unvanlar;
          this.changeDetectorRef.detectChanges();
        },
        error: (error) => {
          this.errorMessage = this.resolveError(error, 'Ünvan listesi yüklenemedi.');
          this.changeDetectorRef.detectChanges();
          this.retryLoadData();
        },
      });
  }

  private retryScheduled = false;

  private retryLoadData(): void {
    if (this.retryScheduled) {
      return;
    }

    this.retryScheduled = true;

    window.setTimeout(() => {
      this.retryScheduled = false;

      const needsRetry =
        !this.personeller.length || !this.subeler.length || !this.unvanlar.length;

      if (needsRetry) {
        this.loadData();
      }
    }, 1500);
  }

  private resolveError(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse) {
      if (typeof error.error === 'string' && error.error.trim()) {
        return error.error;
      }
    }

    return fallback;
  }
}
