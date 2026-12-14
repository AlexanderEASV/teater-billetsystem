import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { Forestilling, Opforelse } from './modeller';

@Injectable({ providedIn: 'root' })
export class TeaterService {
  private http = inject(HttpClient);
  private api  = 'http://localhost:5104/api';

  hentForestillinger(): Observable<Forestilling[]> {
    return this.http.get<Forestilling[]>(`${this.api}/forestillinger`);
  }

  hentOpforelser(forestillingId: number): Observable<Opforelse[]> {
    return this.http.get<Opforelse[]>(`${this.api}/forestillinger/${forestillingId}/opforelser`);
  }
}
