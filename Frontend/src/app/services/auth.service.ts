
import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

import { environment } from '../../environments/environment';
import {
  AuthResponse,
  LoginRequest,
  RegisterRequest
} from '../models/auth';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly apiUrl = `${environment.apiUrl}/Auth`;
  private readonly storageKey = 'ecommerceAuth';

  currentUser = signal<AuthResponse | null>(null);

  constructor(private http: HttpClient) {
    this.restoreSession();
  }

  get token(): string | null {
    return this.isTokenValid()
      ? this.currentUser()?.token ?? null
      : null;
  }

  get customerId(): number | null {
    return this.isLoggedIn
      ? this.currentUser()?.customerId ?? null
      : null;
  }

  get isLoggedIn(): boolean {
    return this.isTokenValid();
  }

  get isAdmin(): boolean {
    return this.hasRole('Admin');
  }

  register(data: RegisterRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${this.apiUrl}/register`, data)
      .pipe(tap(response => this.saveSession(response)));
  }

  login(data: LoginRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${this.apiUrl}/login`, data)
      .pipe(tap(response => this.saveSession(response)));
  }

  logout(): void {
    localStorage.removeItem(this.storageKey);
    this.currentUser.set(null);
  }

  hasRole(role: string): boolean {
    return this.isTokenValid() &&
      this.getRoleFromToken() === role;
  }

  private saveSession(response: AuthResponse): void {
    this.currentUser.set(response);

    localStorage.setItem(
      this.storageKey,
      JSON.stringify(response)
    );
  }

  private restoreSession(): void {
    const storedSession = localStorage.getItem(this.storageKey);

    if (!storedSession) {
      return;
    }

    try {
      const response = JSON.parse(storedSession) as AuthResponse;

      if (!response.token || !this.isResponseTokenValid(response)) {
        this.logout();
        return;
      }

      this.currentUser.set(response);
    } catch {
      this.logout();
    }
  }

  private isTokenValid(): boolean {
    const session = this.currentUser();

    return session !== null &&
      this.isResponseTokenValid(session);
  }

  private isResponseTokenValid(session: AuthResponse): boolean {
    try {
      const payload = this.decodeTokenPayload(session.token);
      const expiry = Number(payload['exp']);

      if (!expiry) {
        return new Date(session.expiresAt).getTime() > Date.now();
      }

      return expiry * 1000 > Date.now();
    } catch {
      return false;
    }
  }

  private getRoleFromToken(): string | null {
    const token = this.currentUser()?.token;

    if (!token) {
      return null;
    }

    try {
      const payload = this.decodeTokenPayload(token);

      return (
        payload['role'] ??
        payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ??
        payload['roles'] ??
        null
      );
    } catch {
      return null;
    }
  }

  private decodeTokenPayload(token: string): Record<string, any> {
    const payload = token.split('.')[1];

    if (!payload) {
      throw new Error('Invalid JWT format.');
    }

    const base64 = payload
      .replace(/-/g, '+')
      .replace(/_/g, '/');

    const decoded = atob(base64);
    return JSON.parse(decoded);
  }
}
