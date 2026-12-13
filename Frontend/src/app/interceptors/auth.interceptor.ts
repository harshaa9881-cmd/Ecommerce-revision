
import {
  HttpInterceptorFn
} from '@angular/common/http';

import {
  ApplicationRef,
  inject
} from '@angular/core';

import { Observable } from 'rxjs';

import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const appRef = inject(ApplicationRef);

  const token = authService.token;

  const authenticatedRequest = token
    ? req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    })
    : req;

  return new Observable(observer => {
    const subscription = next(authenticatedRequest).subscribe({
      next: response => {
        try {
          observer.next(response);
        } finally {
          // Refresh Angular views after HTTP subscribers
          // have updated their component properties.
          appRef.tick();
        }
      },

      error: error => {
        try {
          observer.error(error);
        } finally {
          appRef.tick();
        }
      },

      complete: () => {
        observer.complete();
      }
    });

    return () => subscription.unsubscribe();
  });
};
