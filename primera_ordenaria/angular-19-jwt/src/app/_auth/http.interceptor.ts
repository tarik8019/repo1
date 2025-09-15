import { HttpInterceptorFn } from '@angular/common/http';
import { StorageService } from './storage.service';
import { inject } from '@angular/core';

export const httpInterceptor: HttpInterceptorFn = (req, next) => {
  const storageService = inject(StorageService);
  const token = storageService.getToken();

  let modifiedReq = req;

  if (token) {
    modifiedReq = req.clone({
      withCredentials: true,
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
  } else {
   
    modifiedReq = req.clone({ withCredentials: true });
  }

  return next(modifiedReq);
};
