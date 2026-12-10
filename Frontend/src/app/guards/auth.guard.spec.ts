import { beforeEach, describe, expect, it, vi } from 'vitest';

import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';

import { AuthService } from '../services/auth.service';
import { authGuard } from './auth.guard';
import { roleGuard } from './role.guard';

describe('Authentication guards', () => {
  const authServiceMock = {
    isLoggedIn: false,
    hasRole: vi.fn()
  };

  beforeEach(() => {
    authServiceMock.isLoggedIn = false;
    authServiceMock.hasRole.mockReset();

    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        {
          provide: AuthService,
          useValue: authServiceMock
        }
      ]
    });
  });

  it('should allow an authenticated user', () => {
    authServiceMock.isLoggedIn = true;

    const result = TestBed.runInInjectionContext(() =>
      authGuard({} as any, { url: '/cart' } as any)
    );

    expect(result).toBe(true);
  });

  it('should redirect an unauthenticated user to login', () => {
    authServiceMock.isLoggedIn = false;

    const result = TestBed.runInInjectionContext(() =>
      authGuard({} as any, { url: '/cart' } as any)
    );

    const router = TestBed.inject(Router);

    expect(router.serializeUrl(result as any))
      .toContain('/login');
  });

  it('should allow a user with the required role', () => {
    authServiceMock.isLoggedIn = true;
    authServiceMock.hasRole.mockReturnValue(true);

    const result = TestBed.runInInjectionContext(() =>
      roleGuard(
        { data: { role: 'Admin' } } as any,
        {} as any
      )
    );

    expect(result).toBe(true);
    expect(authServiceMock.hasRole).toHaveBeenCalledWith('Admin');
  });

  it('should redirect a user without the required role', () => {
    authServiceMock.isLoggedIn = true;
    authServiceMock.hasRole.mockReturnValue(false);

    const result = TestBed.runInInjectionContext(() =>
      roleGuard(
        { data: { role: 'Admin' } } as any,
        {} as any
      )
    );

    const router = TestBed.inject(Router);

    expect(router.serializeUrl(result as any)).toBe('/');
  });

  it('should redirect an unauthenticated user to login from a role route', () => {
    authServiceMock.isLoggedIn = false;

    const result = TestBed.runInInjectionContext(() =>
      roleGuard(
        { data: { role: 'Admin' } } as any,
        {} as any
      )
    );

    const router = TestBed.inject(Router);

    expect(router.serializeUrl(result as any)).toContain('/login');
  });
});
