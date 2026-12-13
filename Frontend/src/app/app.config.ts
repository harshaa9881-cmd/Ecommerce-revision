
import {
  ApplicationConfig,
  provideBrowserGlobalErrorListeners,
  provideZoneChangeDetection
} from '@angular/core';

import { provideRouter } from '@angular/router';
import {
  provideHttpClient,
  withInterceptors
} from '@angular/common/http';

import { routes } from './app.routes';
import { authInterceptor } from './interceptors/auth.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),

    // Restore automatic change detection for
    // asynchronous HTTP subscription callbacks.
    provideZoneChangeDetection(),

    provideRouter(routes),

    provideHttpClient(
      withInterceptors([authInterceptor])
    )
  ]
};
