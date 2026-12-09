
import {
  afterEach,
  beforeEach,
  describe,
  expect,
  it
} from 'vitest';

import { TestBed } from '@angular/core/testing';

import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import {
  provideHttpClient
} from '@angular/common/http';

import { AuthService } from './auth.service';
import { AuthResponse } from '../models/auth';
import { environment } from '../../environments/environment';

function createToken(
  role = 'Customer',
  expirySeconds = 3600
): string {
  const header = btoa(
    JSON.stringify({
      alg: 'none',
      typ: 'JWT'
    })
  );

  const payload = btoa(
    JSON.stringify({
      sub: '1',
      role,
      exp: Math.floor(Date.now() / 1000) + expirySeconds
    })
  );

  return `${header}.${payload}.signature`;
}

function createResponse(
  role = 'Customer'
): AuthResponse {
  return {
    customerId: 1,
    fullName: 'Test Customer',
    email: 'customer@test.com',
    role,
    token: createToken(role),
    expiresAt: new Date(
      Date.now() + 3600000
    ).toISOString()
  };
}

describe('AuthService', () => {
  let service: AuthService;
  let httpMock: HttpTestingController;

  const apiUrl = `${environment.apiUrl}/Auth`;

  function configureService(): void {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);
  }

  beforeEach(() => {
    localStorage.clear();
    configureService();
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should register a customer and save the session', () => {
    const response = createResponse();

    service.register({
      fullName: 'Test Customer',
      email: 'customer@test.com',
      password: 'Password123',
      phoneNumber: null
    }).subscribe();

    const request = httpMock.expectOne(
      `${apiUrl}/register`
    );

    expect(request.request.method).toBe('POST');

    request.flush(response, {
      status: 201,
      statusText: 'Created'
    });

    expect(service.currentUser()).toEqual(response);
    expect(service.isLoggedIn).toBe(true);

    expect(
      localStorage.getItem('ecommerceAuth')
    ).not.toBeNull();
  });

  it('should login and save the session', () => {
    const response = createResponse();

    service.login({
      email: 'customer@test.com',
      password: 'Password123'
    }).subscribe();

    const request = httpMock.expectOne(
      `${apiUrl}/login`
    );

    expect(request.request.method).toBe('POST');

    request.flush(response);

    expect(service.currentUser()).toEqual(response);
    expect(service.isLoggedIn).toBe(true);
  });

  it('should restore a valid session from localStorage', () => {
    const response = createResponse();

    localStorage.setItem(
      'ecommerceAuth',
      JSON.stringify(response)
    );

    // Create a fresh service after saving the session.
    TestBed.resetTestingModule();
    configureService();

    expect(service.isLoggedIn).toBe(true);

    expect(service.currentUser()?.email).toBe(
      'customer@test.com'
    );
  });

  it('should clear the session on logout', () => {
    const response = createResponse();

    service.login({
      email: response.email,
      password: 'Password123'
    }).subscribe();

    httpMock
      .expectOne(`${apiUrl}/login`)
      .flush(response);

    service.logout();

    expect(service.currentUser()).toBeNull();
    expect(service.isLoggedIn).toBe(false);

    expect(
      localStorage.getItem('ecommerceAuth')
    ).toBeNull();
  });

  it('should identify an Admin using the JWT role claim', () => {
    const response = createResponse('Admin');

    // Set the authenticated session on the existing service.
    service.currentUser.set(response);

    expect(service.isAdmin).toBe(true);
    expect(service.hasRole('Admin')).toBe(true);
    expect(service.hasRole('Customer')).toBe(false);
  });

  it('should not accept an expired token', () => {
    const response = createResponse();

    response.token = createToken('Customer', -60);
    response.expiresAt = new Date(
      Date.now() - 60000
    ).toISOString();

    service.currentUser.set(response);

    expect(service.isLoggedIn).toBe(false);
    expect(service.token).toBeNull();
  });

  it('should remove invalid session data', () => {
    localStorage.setItem(
      'ecommerceAuth',
      'invalid-json'
    );

    // The constructor must read the invalid value.
    TestBed.resetTestingModule();
    configureService();

    expect(service.currentUser()).toBeNull();

    expect(
      localStorage.getItem('ecommerceAuth')
    ).toBeNull();
  });
});
