import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { environment } from '../../environments/environment';
import { AuthResponse } from './models';

const storageKey = 'haramain.auth';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly session = signal<AuthResponse | null>(this.read());
  readonly user = this.session.asReadonly();
  readonly isAdmin = computed(() => this.session()?.role === 'Admin');

  token(): string | null {
    return this.session()?.accessToken ?? null;
  }

  register(fullName: string, email: string, password: string) {
    return this.http.post<AuthResponse>(`${environment.apiBaseUrl}/api/auth/register`, {
      fullName,
      email,
      password,
      preferredLanguage: 'en',
    });
  }

  login(email: string, password: string) {
    return this.http.post<AuthResponse>(`${environment.apiBaseUrl}/api/auth/login`, { email, password });
  }

  save(response: AuthResponse) {
    localStorage.setItem(storageKey, JSON.stringify(response));
    this.session.set(response);
  }

  logout() {
    const refresh = this.session()?.refreshToken;
    if (refresh) {
      this.http.post(`${environment.apiBaseUrl}/api/auth/logout`, { refreshToken: refresh }).subscribe({ error: () => undefined });
    }
    localStorage.removeItem(storageKey);
    this.session.set(null);
  }

  private read(): AuthResponse | null {
    if (typeof localStorage === 'undefined') return null;
    const raw = localStorage.getItem(storageKey);
    if (!raw) return null;
    try {
      return JSON.parse(raw) as AuthResponse;
    } catch {
      return null;
    }
  }
}
