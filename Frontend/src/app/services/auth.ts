import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { LoginResponse } from '../model/auth-data';
import { API_BASE_URL } from './api-config';
import { StateService } from './state-service';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly url = `${API_BASE_URL}/auth`;

  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly storage = inject(StateService);

  private readonly session = signal<LoginResponse | null>(this.storage.getValue());
  readonly user = computed(() => this.session()?.user ?? null);
  readonly isAdmin = computed(() => this.user()?.role === 'Admin');

  login(username: string, password: string): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${this.url}/login`, {
        username: username.trim(),
        password,
      })
      .pipe(
        tap((response) => {
          this.storage.setValue(response);
          this.session.set(response);
        }),
      );
  }

  register(name: string, email: string, username: string, password: string): Observable<unknown> {
    return this.http.post(`${this.url}/register`, {
      name: name.trim(),
      email: email.trim(),
      username: username.trim(),
      password,
    });
  }

  getToken(): string | null {
    return this.isAuthenticated() ? (this.session()?.accessToken ?? null) : null;
  }

  isAuthenticated(): boolean {
    const session = this.session();
    if (session === null) {
      return false;
    }

    if (Date.parse(session.expiresAtUtc) > Date.now()) {
      return true;
    }

    this.clearSession();
    return false;
  }

  updateFullName(fullName: string): void {
    const session = this.session();
    if (session === null) {
      return;
    }

    const next: LoginResponse = {
      ...session,
      user: { ...session.user, fullName },
    };
    this.storage.setValue(next);
    this.session.set(next);
  }

  logout(blocked = false): void {
    this.clearSession();
    void this.router.navigate(['/login'], blocked ? { queryParams: { blocked: 'true' } } : {});
  }

  private clearSession(): void {
    this.session.set(null);
    this.storage.deleteValue();
  }
}
