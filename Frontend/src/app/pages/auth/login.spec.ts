
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, Router, provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';

import { Login } from './login';
import { AuthService } from '../../services/auth.service';
import { AuthResponse } from '../../models/auth';

describe('Login', () => {
  let fixture: ComponentFixture<Login>;
  let component: Login;

  const response: AuthResponse = {
    customerId: 1,
    fullName: 'Test Customer',
    email: 'customer@test.com',
    role: 'Customer',
    token: 'test-token',
    expiresAt: new Date(Date.now() + 3600000).toISOString()
  };

  const authServiceMock = {
    login: vi.fn()
  };

  const routerMock = {
    navigate: vi.fn(),
    navigateByUrl: vi.fn()
  };

  beforeEach(async () => {
    authServiceMock.login.mockReset();
    routerMock.navigate.mockReset();
    routerMock.navigateByUrl.mockReset();

    await TestBed.configureTestingModule({
      imports: [Login],
      providers: [
        provideRouter([]),
        {
          provide: AuthService,
          useValue: authServiceMock
        },
        {
          provide: Router,
          useValue: routerMock
        },
        {
          provide: ActivatedRoute,
          useValue: {
            snapshot: {
              queryParamMap: {
                get: vi.fn().mockReturnValue(null)
              }
            }
          }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Login);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the login component', () => {
    expect(component).toBeTruthy();
  });

  it('should show a validation message when fields are empty', () => {
    component.onLogin();

    expect(component.errorMessage)
      .toBe('Enter your email and password.');

    expect(authServiceMock.login).not.toHaveBeenCalled();
  });

  it('should login a customer successfully', () => {
    authServiceMock.login.mockReturnValue(of(response));

    component.email = 'customer@test.com';
    component.password = 'Password123';

    component.onLogin();

    expect(authServiceMock.login).toHaveBeenCalledWith({
      email: 'customer@test.com',
      password: 'Password123'
    });

    expect(routerMock.navigate).toHaveBeenCalledWith(['/products']);
    expect(component.isLoading).toBe(false);
  });

  it('should navigate an Admin to the categories page', () => {
    authServiceMock.login.mockReturnValue(
      of({ ...response, role: 'Admin' })
    );

    component.email = 'admin@test.com';
    component.password = 'Password123';

    component.onLogin();

    expect(routerMock.navigate).toHaveBeenCalledWith(['/categories']);
  });

  it('should display an API error when login fails', () => {
    authServiceMock.login.mockReturnValue(
      throwError(() => ({
        error: { message: 'Invalid email or password.' }
      }))
    );

    component.email = 'customer@test.com';
    component.password = 'WrongPassword';

    component.onLogin();

    expect(component.errorMessage)
      .toBe('Invalid email or password.');

    expect(component.isLoading).toBe(false);
  });
});
