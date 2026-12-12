import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, timeout } from 'rxjs';
import { apiBaseUrl } from './api';

export interface TransferRequest {
  gonderenHesapId: number;
  aliciHesapId: number;
  aliciIban: string;
  aliciAdSoyad: string | null;
  transferTipi: number;
  tutar: number;
  aciklama: string | null;
  transferDurum: number;
}

export interface TransferResponse extends TransferRequest {
  id: number;
  islemTarihi: string;
  gonderenHesapNo: string | null;
  gonderenHesapSahibi: string | null;
}

@Injectable({ providedIn: 'root' })
export class TransferService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${apiBaseUrl}/Transfer`;

  getAll(): Observable<TransferResponse[]> {
    return this.http.get<TransferResponse[]>(this.apiUrl).pipe(timeout(8000));
  }

  create(payload: TransferRequest, personelId: number): Observable<string> {
    return this.http
      .post(this.apiUrl, payload, {
        params: new HttpParams().set('personelId', personelId),
        responseType: 'text',
      })
      .pipe(timeout(8000));
  }

  getByHesapId(hesapId: number): Observable<TransferResponse[]> {
    return this.http.get<TransferResponse[]>(`${this.apiUrl}/hesap/${hesapId}`).pipe(timeout(8000));
  }
}
