import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { LoginSvar } from './modeller';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private api = 'http://localhost:5104/api/auth';

  login(brugernavn: string, password: string): Observable<LoginSvar> {
    return this.http.post<LoginSvar>(`${this.api}/login`, { brugernavn, password }).pipe(
      tap(svar => sessionStorage.setItem('token', svar.token))
    );
  }

  hentToken(): string | null {
    return sessionStorage.getItem('token');
  }

  erLoggetInd(): boolean {
    return this.hentToken() !== null;
  }

  logUd() {
    sessionStorage.removeItem('token');
  }
}
