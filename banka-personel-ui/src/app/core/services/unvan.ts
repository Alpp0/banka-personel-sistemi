import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, timeout } from 'rxjs';
import { apiBaseUrl } from './api';

export interface UnvanResponse {
  id: number;
  unvanAdi: string;
}

@Injectable({
  providedIn: 'root',
})
export class UnvanService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${apiBaseUrl}/Unvan`;

  getAll(): Observable<UnvanResponse[]> {
    return this.http.get<UnvanResponse[]>(this.apiUrl).pipe(timeout(8000));
  }
}
