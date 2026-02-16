import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class SalesforceService {
  private readonly http = inject(HttpClient);
  private readonly api = inject(ApiService);

  get baseUrl(): string {
    return `${this.api.baseUrl}/salesforce`;
  }

  validateConnection(organizationId: string): Observable<boolean> {
    return of(false); // Phase 3: implement
  }
}
