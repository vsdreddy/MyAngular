import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map, catchError, of } from 'rxjs';
import type { Organization, CreateOrganizationRequest, UpdateOrganizationRequest } from '../../shared/models/organization.model';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class OrganizationService {
  private readonly http = inject(HttpClient);
  private readonly api = inject(ApiService);

  private get url(): string {
    return `${this.api.baseUrl}/organizations`;
  }

  getAll(): Observable<Organization[]> {
    return this.http.get<Organization[]>(this.url).pipe(
      catchError(() => of([]))
    );
  }

  getById(id: string): Observable<Organization | null> {
    return this.http.get<Organization>(`${this.url}/${id}`).pipe(
      catchError(() => of(null))
    );
  }

  create(request: CreateOrganizationRequest): Observable<Organization | null> {
    return this.http.post<Organization>(this.url, request).pipe(
      catchError(() => of(null))
    );
  }

  update(id: string, request: UpdateOrganizationRequest): Observable<Organization | null> {
    return this.http.put<Organization>(`${this.url}/${id}`, request).pipe(
      catchError(() => of(null))
    );
  }

  delete(id: string): Observable<boolean> {
    return this.http.delete(`${this.url}/${id}`, { observe: 'response' }).pipe(
      map(() => true),
      catchError(() => of(false))
    );
  }
}
