import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, timeout } from 'rxjs';
import { apiBaseUrl } from './api';

export interface DovizIslemRequest {
  musteriId: number;
  kaynakHesapId: number;
  hedefHesapId: number;
  islemTipi: number;
  kaynakDoviz: number;
  hedefDoviz: number;
  kur: number;
  kaynakTutar: number;
  hedefTutar: number;
}
export interface DovizIslemResponse extends DovizIslemRequest {
  id: number;
  islemTarihi: string;
}
export interface DovizKurResponse { usdAlis:number; usdSatis:number; eurAlis:number; eurSatis:number; }

@Injectable({ providedIn: 'root' })
export class DovizIslemService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${apiBaseUrl}/DovizIslem`;

  getAll(): Observable<DovizIslemResponse[]> {
    return this.http.get<DovizIslemResponse[]>(this.apiUrl).pipe(timeout(8000));
  }

  execute(islem: 'al' | 'sat', payload: DovizIslemRequest, personelId: number): Observable<string> {
    return this.http.post(`${this.apiUrl}/${islem}`, payload, {
      params: new HttpParams().set('personelId', personelId), responseType: 'text',
    }).pipe(timeout(8000));
  }
  getRates(): Observable<DovizKurResponse> { return this.http.get<DovizKurResponse>(`${this.apiUrl}/kurlar`).pipe(timeout(8000)); }
}
