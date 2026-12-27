import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  LoginRequest,
  LoginResponse
} from '../models/auth.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private http = inject(HttpClient);
  private readonly storageKey = 'campusbook_session';

  private session = signal<LoginResponse | null>(
    this.restoreSession()
  );

  readonly utilisateur = this.session.asReadonly();

  login(credentials: LoginRequest) {
    return this.http.post<LoginResponse>(
      `${environment.apiUrl}/auth/login`,
      credentials
    ).pipe(
      tap(response => {
        sessionStorage.setItem(
          this.storageKey,
          JSON.stringify(response)
        );
        this.session.set(response);
      })
    );
  }

  getToken(): string | null {
    const session = this.session();

    if (!session) {
      return null;
    }

    if (Date.parse(session.expiration) <= Date.now()) {
      this.logout();
      return null;
    }

    return session.token;
  }

  isAuthenticated(): boolean {
    return this.getToken() !== null;
  }

  isAdmin(): boolean {
    return this.session()?.role === 'ADMINISTRATEUR';
  }

  logout(): void {
    sessionStorage.removeItem(this.storageKey);
    this.session.set(null);
  }

  private restoreSession(): LoginResponse | null {
    try {
      const data = sessionStorage.getItem(this.storageKey);

      if (!data) return null;

      const session = JSON.parse(data) as LoginResponse;

      if (
        !session.token ||
        !Number.isFinite(Date.parse(session.expiration)) ||
        Date.parse(session.expiration) <= Date.now()
      ) {
        sessionStorage.removeItem(this.storageKey);
        return null;
      }

      return session;
    } catch {
      return null;
    }
  }
}
