import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { Router } from '@angular/router';
import { TeaterService } from '../teater.service';
import { Forestilling, Opforelse } from '../modeller';

@Component({
  imports: [DatePipe],
  selector: 'app-forestillinger',
  styleUrl: './forestillinger.css',
  templateUrl: './forestillinger.html',
})
export class Forestillinger implements OnInit {
  private service = inject(TeaterService);
  private router = inject(Router);

  forestillinger = signal<Forestilling[]>([]);
  valgt = signal<Forestilling | null>(null);
  opforelser = signal<Opforelse[]>([]);
  fejl = signal('');

  ngOnInit() {
    this.service.hentForestillinger().subscribe({
      next: data => this.forestillinger.set(data),
      error: () => this.fejl.set('Vi kunne ikke hente forestillingerne. Prøv igen om lidt.')
    });
  }

  vaelgForestilling(forestilling: Forestilling) {
    this.valgt.set(forestilling);
    this.service.hentOpforelser(forestilling.id).subscribe(data => this.opforelser.set(data));
  }

  vaelgDato(opforelse: Opforelse) {
    this.router.navigate(['/pladskort', opforelse.id]);
  }
}
