import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, timeout } from 'rxjs';
import { apiBaseUrl } from './api';

export interface SubeResponse {
  id: number;
  subeKodu: string;
  subeAdi: string;
  sehir: string;
  ilce: string;
  aktifMi: boolean;
}

@Injectable({
  providedIn: 'root',
})
export class SubeService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${apiBaseUrl}/Sube`;

  getAll(): Observable<SubeResponse[]> {
    return this.http.get<SubeResponse[]>(this.apiUrl).pipe(timeout(8000));
  }

  create(payload: { subeAdi: string; sehir: string; ilce: string }, islemYapanPersonelId: number): Observable<SubeResponse> {
    const params = new HttpParams().set('islemYapanPersonelId', islemYapanPersonelId);
    return this.http.post<SubeResponse>(this.apiUrl, payload, { params }).pipe(timeout(8000));
  }

  deactivate(id: number, islemYapanPersonelId: number): Observable<string> {
    const params = new HttpParams().set('islemYapanPersonelId', islemYapanPersonelId);
    return this.http.put(this.apiUrl + `/${id}/pasif`, null, { params, responseType: 'text' }).pipe(timeout(8000));
  }

  activate(id: number, islemYapanPersonelId: number): Observable<string> {
    const params = new HttpParams().set('islemYapanPersonelId', islemYapanPersonelId);
    return this.http.put(this.apiUrl + `/${id}/aktif`, null, { params, responseType: 'text' }).pipe(timeout(8000));
  }

  hardDelete(id: number, islemYapanPersonelId: number): Observable<string> {
    const params = new HttpParams().set('islemYapanPersonelId', islemYapanPersonelId);
    return this.http.delete(this.apiUrl + `/${id}/kalici`, { params, responseType: 'text' }).pipe(timeout(8000));
  }
}
