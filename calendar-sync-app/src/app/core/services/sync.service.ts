import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class SyncService {
  private readonly http = inject(HttpClient);
  private readonly api = inject(ApiService);

  get baseUrl(): string {
    return `${this.api.baseUrl}/sync`;
  }

  startSync(organizationId: string, mailboxId?: string): Observable<unknown> {
    return of(null); // Phase 4: implement
  }

  getLogs(organizationId: string): Observable<unknown[]> {
    return of([]); // Phase 4: implement
  }
}
