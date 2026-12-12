import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map, timeout } from 'rxjs';
import { apiBaseUrl } from './api';

export interface HesapResponse {
  id: number;
  musteriId: number;
  subeId: number;
  hesapNo: string;
  iban: string;
  hesapTipi: number;
  doviz: number;
  hesapDurumu: number;
  bakiye: number;
  acilisTarihi: string;
  kapanisTarihi?: string | null;
  acanPersonelId: number;
}

export interface HesapCreateRequest {
  musteriId: number;
  subeId: number;
  hesapTipi: number;
  doviz: number;
}

@Injectable({
  providedIn: 'root',
})
export class HesapService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${apiBaseUrl}/Hesap`;

  getAll(): Observable<HesapResponse[]> {
    return this.http
      .get<HesapResponse[]>(this.apiUrl)
      .pipe(timeout(8000));
  }

  create(
    payload: HesapCreateRequest,
    personelId: number,
    recordUser: string,
  ): Observable<HesapResponse> {
    const params = new HttpParams()
      .set('personelId', personelId)
      .set('recordUser', recordUser);

    return this.http
      .post<HesapResponse>(this.apiUrl, payload, { params })
      .pipe(timeout(8000));
  }

  getByMusteriId(musteriId: number): Observable<HesapResponse[]> {
    return this.http
      .get<HesapResponse[]>(`${this.apiUrl}/musteri/${musteriId}`)
      .pipe(timeout(8000));
  }

  getByIban(iban: string): Observable<HesapResponse> {
    return this.http.get<HesapResponse>(`${this.apiUrl}/iban/${encodeURIComponent(iban)}`).pipe(timeout(8000));
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`).pipe(timeout(8000));
  }

  deactivate(id: number): Observable<void> {
    return this.http
      .patch(`${this.apiUrl}/${id}/durum`, { hesapDurumu: 2 }, { responseType: 'text' })
      .pipe(map(() => undefined), timeout(8000));
  }

  activate(id: number): Observable<void> {
    return this.http
      .patch(`${this.apiUrl}/${id}/durum`, { hesapDurumu: 1 }, { responseType: 'text' })
      .pipe(map(() => undefined), timeout(8000));
  }
}
