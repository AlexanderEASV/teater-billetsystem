import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { Bestilling, Forestilling, GodkendData, Opforelse, Plads, ReservationSvar } from './modeller';

@Injectable({ providedIn: 'root' })
export class TeaterService {
  private http = inject(HttpClient);
  private api = 'http://localhost:5104/api';

  hentForestillinger(): Observable<Forestilling[]> {
    return this.http.get<Forestilling[]>(`${this.api}/forestillinger`);
  }

  hentOpforelser(forestillingId: number): Observable<Opforelse[]> {
    return this.http.get<Opforelse[]>(`${this.api}/forestillinger/${forestillingId}/opforelser`);
  }

  hentPladser(opforelseId: number): Observable<Plads[]> {
    return this.http.get<Plads[]>(`${this.api}/opforelser/${opforelseId}/pladser`);
  }

  reserver(opforelseId: number, pladsId: number): Observable<ReservationSvar> {
    return this.http.post<ReservationSvar>(`${this.api}/bestillinger`, { opforelseId, pladsId });
  }

  tilfoejPlads(bestillingId: number, pladsId: number): Observable<ReservationSvar> {
    return this.http.post<ReservationSvar>(`${this.api}/bestillinger/${bestillingId}/pladser/${pladsId}`, {});
  }

  fjernPlads(bestillingId: number, pladsId: number): Observable<void> {
    return this.http.delete<void>(`${this.api}/bestillinger/${bestillingId}/pladser/${pladsId}`);
  }

  annuller(bestillingId: number): Observable<void> {
    return this.http.put<void>(`${this.api}/bestillinger/${bestillingId}/annuller`, {});
  }

  hentBestilling(bestillingId: number): Observable<Bestilling> {
    return this.http.get<Bestilling>(`${this.api}/bestillinger/${bestillingId}`);
  }

  godkend(bestillingId: number, data: GodkendData): Observable<Bestilling> {
    return this.http.put<Bestilling>(`${this.api}/bestillinger/${bestillingId}/godkend`, data);
  }
}
