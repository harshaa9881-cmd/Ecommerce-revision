
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { TestBed } from '@angular/core/testing';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import {
  HttpClient,
  provideHttpClient,
  withInterceptors
} from '@angular/common/http';

import { authInterceptor } from './auth.interceptor';
import { AuthResponse } from '../models/auth';

function createToken(): string {
  const header = btoa(JSON.stringify({ alg: 'none', typ: 'JWT' }));
  const payload = btoa(JSON.stringify({
    role: 'Customer',
    exp: Math.floor(Date.now() / 1000) + 3600
  }));

  return `${header}.${payload}.signature`;
}

describe('authInterceptor', () => {
  let http: HttpClient;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();

    const session: AuthResponse = {
      customerId: 1,
      fullName: 'Test Customer',
      email: 'customer@test.com',
      role: 'Customer',
      token: createToken(),
      expiresAt: new Date(Date.now() + 3600000).toISOString()
    };

    localStorage.setItem('ecommerceAuth', JSON.stringify(session));

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(
          withInterceptors([authInterceptor])
        ),
        provideHttpClientTesting()
      ]
    });

    http = TestBed.inject(HttpClient);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  it('should attach the JWT Bearer token', () => {
    http.get('/api/Products').subscribe();

    const request = httpMock.expectOne('/api/Products');

    expect(request.request.headers.get('Authorization'))
      .toBe(`Bearer ${JSON.parse(
        localStorage.getItem('ecommerceAuth')!
      ).token}`);

    request.flush([]);
  });

  it('should not attach a token when no session exists', () => {
    localStorage.removeItem('ecommerceAuth');

    http.get('/api/Products').subscribe();

    const request = httpMock.expectOne('/api/Products');

    expect(request.request.headers.has('Authorization')).toBe(false);

    request.flush([]);
  });
});
