import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class ExchangeService {
  private readonly http = inject(HttpClient);
  private readonly api = inject(ApiService);

  get baseUrl(): string {
    return `${this.api.baseUrl}/exchange`;
  }

  testConnection(organizationId: string): Observable<boolean> {
    return this.http.get<boolean>(`${this.baseUrl}/test/${organizationId}`).pipe(
      // Phase 2: implement; until then API may not exist
    ) as Observable<boolean>;
  }
}
