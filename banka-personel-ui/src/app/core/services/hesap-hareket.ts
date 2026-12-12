import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, timeout } from 'rxjs';
import { apiBaseUrl } from './api';

export interface HesapHareketResponse {
  id: number;
  hesapId: number;
  islemTipi: string;
  tutar: number;
  bakiyeSonrasi: number;
  aciklama?: string | null;
  islemTarihi: string;
  personelAdi?: string | null;
}

export interface ParaYatirRequest {
  hesapId: number;
  tutar: number;
  aciklama?: string | null;
}

export interface ParaCekRequest {
  hesapId: number;
  tutar: number;
  aciklama?: string | null;
}

export interface VirmanRequest {
  kaynakHesapId: number;
  hedefHesapId: number;
  tutar: number;
  aciklama?: string | null;
}

@Injectable({
  providedIn: 'root',
})
export class HesapHareketService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${apiBaseUrl}/HesapHareket`;

  getAll(): Observable<HesapHareketResponse[]> {
    return this.http.get<HesapHareketResponse[]>(this.apiUrl).pipe(timeout(8000));
  }

  paraYatir(payload: ParaYatirRequest, personelId: number): Observable<string> {
    const params = new HttpParams().set('personelId', personelId);

    return this.http
      .post(`${this.apiUrl}/para-yatir`, payload, { params, responseType: 'text' })
      .pipe(timeout(8000));
  }

  paraCek(payload: ParaCekRequest, personelId: number): Observable<string> {
    const params = new HttpParams().set('personelId', personelId);

    return this.http
      .post(`${this.apiUrl}/para-cek`, payload, { params, responseType: 'text' })
      .pipe(timeout(8000));
  }

  getByHesapId(hesapId: number): Observable<HesapHareketResponse[]> {
    return this.http
      .get<HesapHareketResponse[]>(`${this.apiUrl}/hesap/${hesapId}`)
      .pipe(timeout(8000));
  }

  virman(payload: VirmanRequest, personelId: number): Observable<string> {
    return this.http
      .post(`${this.apiUrl}/virman`, payload, {
        params: new HttpParams().set('personelId', personelId),
        responseType: 'text',
      })
      .pipe(timeout(8000));
  }
}
