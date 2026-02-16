import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { ApiService } from '../services/api.service';

export const apiBaseInterceptor: HttpInterceptorFn = (req, next) => {
  const api = inject(ApiService);
  const base = api.baseUrl;
  if (base && !req.url.startsWith('http')) {
    const url = req.url.startsWith('/') ? `${base.replace(/\/$/, '')}${req.url}` : `${base}/${req.url}`;
    req = req.clone({ url });
  }
  return next(req);
};
