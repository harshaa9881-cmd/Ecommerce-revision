
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';

import { Register } from './register';
import { AuthService } from '../../services/auth.service';

describe('Register', () => {
  let fixture: ComponentFixture<Register>;
  let component: Register;
  let router: Router;

  const authServiceMock = {
    register: vi.fn()
  };

  beforeEach(async () => {
    authServiceMock.register.mockReset();

    await TestBed.configureTestingModule({
      imports: [Register],
      providers: [
        provideRouter([]),
        {
          provide: AuthService,
          useValue: authServiceMock
        }
      ]
    }).compileComponents();

    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigate');

    fixture = TestBed.createComponent(Register);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the registration component', () => {
    expect(component).toBeTruthy();
  });

  it('should reject passwords that do not match', () => {
    component.password = 'Password123';
    component.confirmPassword = 'Different123';

    component.onRegister();

    expect(component.errorMessage).toBe('Passwords do not match.');
    expect(authServiceMock.register).not.toHaveBeenCalled();
  });

  it('should register a customer successfully', () => {
    authServiceMock.register.mockReturnValue(of({
      customerId: 1,
      fullName: 'Test Customer',
      email: 'customer@test.com',
      role: 'Customer',
      token: 'test-token',
      expiresAt: new Date(Date.now() + 3600000).toISOString()
    }));

    component.fullName = 'Test Customer';
    component.email = 'customer@test.com';
    component.password = 'Password123';
    component.confirmPassword = 'Password123';
    component.phoneNumber = '9876543210';

    component.onRegister();

    expect(authServiceMock.register).toHaveBeenCalledWith({
      fullName: 'Test Customer',
      email: 'customer@test.com',
      password: 'Password123',
      phoneNumber: '9876543210'
    });

    expect(router.navigate).toHaveBeenCalledWith(['/products']);
    expect(component.isLoading).toBe(false);
  });

  it('should display an API error when registration fails', () => {
    authServiceMock.register.mockReturnValue(
      throwError(() => ({
        error: {
          message: 'An account with this email already exists.'
        }
      }))
    );

    component.fullName = 'Test Customer';
    component.email = 'customer@test.com';
    component.password = 'Password123';
    component.confirmPassword = 'Password123';

    component.onRegister();

    expect(component.errorMessage)
      .toBe('An account with this email already exists.');

    expect(component.isLoading).toBe(false);
  });
});
