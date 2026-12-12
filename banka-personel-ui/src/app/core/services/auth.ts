import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { apiBaseUrl } from './api';

export interface LoginRequest {
  sicilNo: string;
  sifre: string;
}

export interface PersonelResponse {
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

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${apiBaseUrl}/Personel`;

  login(payload: LoginRequest): Observable<PersonelResponse> {
    return this.http
      .post<PersonelResponse>(`${this.apiUrl}/giris`, payload)
      .pipe(tap((user) => localStorage.setItem('personel', JSON.stringify(user))));
  }

  isLoggedIn(): boolean {
    return !!localStorage.getItem('personel');
  }

  getCurrentUser(): PersonelResponse | null {
    const rawUser = localStorage.getItem('personel');
    if (!rawUser) {
      return null;
    }

    try {
      return JSON.parse(rawUser) as PersonelResponse;
    } catch {
      return null;
    }
  }

  logout(): void {
    localStorage.removeItem('personel');
  }
}
