import { Component, OnDestroy, OnInit, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { TeaterService } from '../teater.service';
import { Plads } from '../modeller';

@Component({
  imports: [],
  selector: 'app-pladskort',
  styleUrl: './pladskort.css',
  templateUrl: './pladskort.html',
})
export class Pladskort implements OnInit, OnDestroy {
  private service = inject(TeaterService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  opforelseId = 0;
  pladser = signal<Plads[]>([]);
  valgte = signal<Plads[]>([]);
  bestillingId = signal<number | null>(null);
  udloeberKl = signal<Date | null>(null);
  sekunder = signal(0);
  besked = signal('');
  private timer?: ReturnType<typeof setInterval>;

  samletPris = computed(() => this.valgte().reduce((sum, p) => sum + p.pris, 0));
  omraader = computed(() => [...new Set(this.pladser().map(p => p.omraade))]);
  kategorier = computed(() => [...new Set(this.pladser().map(p => p.kategori))].sort());

  ngOnInit() {
    this.opforelseId = Number(this.route.snapshot.paramMap.get('id'));
    this.hentPladser();
    this.timer = setInterval(() => this.opdaterNedtaelling(), 1000);
  }

  ngOnDestroy() {
    clearInterval(this.timer);
  }

  hentPladser() {
    this.service.hentPladser(this.opforelseId).subscribe({
      next: data => this.pladser.set(data),
      error: () => this.besked.set('Vi kunne ikke hente pladskortet. Prøv igen om lidt.')
    });
  }

  raekker(omraade: string): number[] {
    return [...new Set(this.pladser().filter(p => p.omraade === omraade).map(p => p.raekke))]
      .sort((a, b) => a - b);
  }

  pladserI(omraade: string, raekke: number): Plads[] {
    return this.pladser()
      .filter(p => p.omraade === omraade && p.raekke === raekke)
      .sort((a, b) => a.nummer - b.nummer);
  }

  prisFor(kategori: string): number {
    return this.pladser().find(p => p.kategori === kategori)?.pris ?? 0;
  }

  erValgt(plads: Plads): boolean {
    return this.valgte().some(v => v.id === plads.id);
  }

  klik(plads: Plads) {
    this.besked.set('');

    if (this.erValgt(plads)) {
      this.fjern(plads);
      return;
    }
    if (plads.optaget) {
      return;
    }

    const id = this.bestillingId();
    const kald = id === null
      ? this.service.reserver(this.opforelseId, plads.id)
      : this.service.tilfoejPlads(id, plads.id);

    kald.subscribe({
      next: svar => {
        this.bestillingId.set(svar.bestillingId);
        this.udloeberKl.set(new Date(svar.udloeberKl));
        this.valgte.set([...this.valgte(), plads]);
        this.opdaterNedtaelling();
      },
      error: (fejl: HttpErrorResponse) => this.haandterFejl(fejl)
    });
  }

  fjern(plads: Plads) {
    const id = this.bestillingId();
    if (id === null) {
      return;
    }
    this.service.fjernPlads(id, plads.id).subscribe(() => {
      this.valgte.set(this.valgte().filter(v => v.id !== plads.id));
    });
  }

  haandterFejl(fejl: HttpErrorResponse) {
    if (fejl.status === 409) {
      this.besked.set('Pladsen er lige blevet solgt til en anden. Vælg venligst en anden plads.');
      this.hentPladser();
    } else if (fejl.status === 410) {
      this.tidenErGaaet();
    } else {
      this.besked.set('Noget gik galt. Prøv igen.');
    }
  }

  opdaterNedtaelling() {
    const slut = this.udloeberKl();
    if (slut === null) {
      return;
    }
    const tilbage = Math.max(0, Math.floor((slut.getTime() - Date.now()) / 1000));
    this.sekunder.set(tilbage);
    if (tilbage === 0) {
      this.tidenErGaaet();
    }
  }

  tidenErGaaet() {
    this.bestillingId.set(null);
    this.udloeberKl.set(null);
    this.valgte.set([]);
    this.besked.set('Tiden er gået, og dine pladser er frigivet. Vælg pladser igen for at starte forfra.');
    this.hentPladser();
  }

  nedtaelling(): string {
    const minutter = Math.floor(this.sekunder() / 60);
    const sekunder = this.sekunder() % 60;
    return `${minutter}:${sekunder.toString().padStart(2, '0')}`;
  }

  haster(): boolean {
    return this.sekunder() < 120;
  }

  annuller() {
    const id = this.bestillingId();
    if (id !== null) {
      this.service.annuller(id).subscribe();
    }
    this.router.navigate(['/']);
  }

  fortsaet() {
    this.router.navigate(['/godkend', this.bestillingId()]);
  }
}
