import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, timeout } from 'rxjs';
import { apiBaseUrl } from './api';

export interface PersonelListItem {
  id: number;
  tckn: string;
  sicilNo: string;
  ad: string;
  soyad: string;
  telefon: string;
  eposta: string;
  unvanId: number;
  unvanAdi: string;
  cinsiyet: string;
  subeId: number;
  subeAdi: string;
  aktifMi: boolean;
  yonetimYetkisiVarMi: boolean;
}

export interface PersonelCreateRequest {
  tckn: string;
  sicilNo?: string;
  ad: string;
  soyad: string;
  telefon: string;
  eposta: string;
  unvanId: number;
  cinsiyet: string;
  subeId: number;
  sifre: string;
}

@Injectable({
  providedIn: 'root',
})
export class PersonelService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${apiBaseUrl}/Personel`;

  getAll(): Observable<PersonelListItem[]> {
    return this.http.get<PersonelListItem[]>(this.apiUrl).pipe(timeout(8000));
  }

  create(payload: PersonelCreateRequest, islemYapanPersonelId: number): Observable<PersonelListItem> {
    const params = new HttpParams().set('islemYapanPersonelId', islemYapanPersonelId);
    return this.http.post<PersonelListItem>(this.apiUrl, payload, { params }).pipe(timeout(8000));
  }

  delete(id: number, islemYapanPersonelId: number): Observable<string> {
    const params = new HttpParams().set('islemYapanPersonelId', islemYapanPersonelId);
    return this.http.delete(this.apiUrl + `/${id}`, { params, responseType: 'text' }).pipe(timeout(8000));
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
