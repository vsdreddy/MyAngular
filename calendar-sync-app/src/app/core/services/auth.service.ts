import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of, tap } from 'rxjs';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly api = inject(ApiService);

  login(username: string, password: string): Observable<{ token?: string }> {
    return this.http.post<{ token?: string }>(`${this.api.baseUrl}/auth/login`, { username, password }).pipe(
      tap((res) => {
        if (res?.token) {
          // Store token when JWT is implemented
        }
      }),
      // Placeholder: API returns 501 until Phase 1
    );
  }

  logout(): void {
    // Clear token when implemented
  }

  getToken(): string | null {
    return null; // Phase 1: implement
  }

  isAuthenticated(): boolean {
    return !!this.getToken();
  }
}
