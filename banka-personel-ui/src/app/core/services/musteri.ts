import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, catchError, map, of, throwError, timeout } from 'rxjs';
import { apiBaseUrl } from './api';

export interface MusteriResponse {
  id: number;
  musteriNo?: string | null;
  musteriTipi: number;
  tckn?: string | null;
  vkn?: string | null;
  ad?: string | null;
  soyad?: string | null;
  cinsiyet: number;
  firmaUnvani?: string | null;
  dogumTarihi?: string | null;
  eposta?: string | null;
  subeId: number;
  aktifMi: boolean;
}
export interface MusteriTelefonDetayResponse {
  telefonNo: string;
  birincilMi: boolean;
}

export interface MusteriDetayResponse extends MusteriResponse {
  telefonNo?: string | null;
  telefonlar: MusteriTelefonDetayResponse[];
  il?: string | null;
  ilce?: string | null;
  mahalle?: string | null;
  subeAdi?: string | null;
}

export interface MusteriCreateRequest {
  musteriTipi: number;
  tckn?: string | null;
  vkn?: string | null;
  ad?: string | null;
  soyad?: string | null;
  cinsiyet?: number | null;
  firmaUnvani?: string | null;
  dogumTarihi?: string | null;
  eposta?: string | null;
  subeId: number;
  telefonNo?: string | null;
  telefonlar: { telefonNo: string; birincilMi: boolean }[];
  il?: string | null;
  ilce?: string | null;
  mahalle?: string | null;
}

export interface MusteriUpdateRequest {
  ad?: string | null;
  soyad?: string | null;
  cinsiyet?: number | null;
  firmaUnvani?: string | null;
  dogumTarihi?: string | null;
  eposta?: string | null;
  telefonNo?: string | null;
  telefonlar: { telefonNo: string; birincilMi: boolean }[];
  il?: string | null;
  ilce?: string | null;
  mahalle?: string | null;
}

export interface CinsiyetOption {
  value: number;
  label: string;
}

@Injectable({
  providedIn: 'root',
})
export class MusteriService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${apiBaseUrl}/Musteri`;

  getAll(): Observable<MusteriResponse[]> {
    return this.http
      .get<MusteriResponse[]>(this.apiUrl)
      .pipe(timeout(8000));
  }

  getByTckn(tckn: string): Observable<MusteriResponse> {
    return this.http
      .get<MusteriResponse>(`${this.apiUrl}/tckn/${tckn}`)
      .pipe(timeout(8000));
  }

  checkTcknExists(tckn: string): Observable<boolean> {
    return this.getByTckn(tckn).pipe(
      map(() => true),
      catchError((error) => {
        if (error?.status === 404) {
          return of(false);
        }

        return throwError(() => error);
      }),
    );
  }

  checkVknExists(vkn: string): Observable<boolean> {
    return this.http.get<MusteriResponse>(`${this.apiUrl}/vkn/${vkn}`).pipe(
      timeout(8000),
      map(() => true),
      catchError((error) => {
        if (error?.status === 404) {
          return of(false);
        }

        return throwError(() => error);
      }),
    );
  }

  getDetail(id: number): Observable<MusteriDetayResponse> { return this.http.get<MusteriDetayResponse>(`${this.apiUrl}/${id}/detay`).pipe(timeout(8000)); }

  getCinsiyetler(): Observable<CinsiyetOption[]> {
    return this.http.get<CinsiyetOption[]>(`${this.apiUrl}/cinsiyetler`).pipe(timeout(8000));
  }

  create(payload: MusteriCreateRequest, personelId: number): Observable<MusteriResponse> {
    return this.http.post<MusteriResponse>(this.apiUrl, payload, { params: new HttpParams().set('personelId', personelId) }).pipe(timeout(8000));
  }

  update(id: number, payload: MusteriUpdateRequest, personelId: number): Observable<string> {
    return this.http.put(`${this.apiUrl}/${id}`, payload, {
      params: new HttpParams().set('personelId', personelId),
      responseType: 'text',
    }).pipe(timeout(8000));
  }
}
