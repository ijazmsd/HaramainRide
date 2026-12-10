import { isPlatformBrowser } from '@angular/common';
import { Component, PLATFORM_ID, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ApiService } from '../core/api.service';
import { Vehicle } from '../core/models';
import { Lang, isLang, vehicleSeo } from '../core/seo/catalog';
import { SeoService } from '../core/seo/seo.service';

@Component({
  selector: 'app-vehicles',
  imports: [RouterLink],
  templateUrl: './vehicles.component.html',
})
export class VehiclesComponent {
  private readonly api = inject(ApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly seo = inject(SeoService);
  readonly vehicles = signal<Vehicle[]>([]);
  readonly lang = signal<Lang>('en');

  constructor() {
    const lang = this.route.snapshot.parent?.paramMap.get('lang') ?? this.route.snapshot.paramMap.get('lang');
    const current = isLang(lang) ? lang : 'en';
    this.lang.set(current);
    this.seo.apply(current, null, `/${current}/vehicles`, {
      title: current === 'ar' ? 'المركبات | حرامين رايد' : current === 'ur' ? 'گاڑیاں | حرامین رائیڈ' : current === 'id' ? 'Kendaraan | Haramain Ride' : 'Vehicle fleet | Haramain Ride',
      description: 'Hyundai Staria, Hyundai H-1, Toyota HiAce, and Toyota Camry request options.',
    });
    if (!isPlatformBrowser(inject(PLATFORM_ID))) return;
    this.api.vehicles().subscribe({ next: (rows) => this.vehicles.set(rows) });
  }
}

@Component({
  selector: 'app-vehicle-detail',
  imports: [RouterLink],
  templateUrl: './vehicle-detail.component.html',
})
export class VehicleDetailComponent {
  private readonly api = inject(ApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly seo = inject(SeoService);
  readonly vehicle = signal<Vehicle | null>(null);
  readonly shot = signal('');
  readonly missing = signal(false);
  readonly lang = signal<Lang>('en');
  readonly alt = signal('');

  constructor() {
    const langParam = this.route.snapshot.parent?.paramMap.get('lang');
    const lang = isLang(langParam) ? langParam : 'en';
    this.lang.set(lang);
    const slug = this.route.snapshot.paramMap.get('slug') ?? '';
    const meta = vehicleSeo[slug]?.[lang];
    if (meta) {
      this.alt.set(meta.altExterior);
      this.seo.apply(lang, null, `/${lang}/vehicles/${slug}`, {
        title: meta.title,
        description: meta.description,
        jsonLd: [{
          '@context': 'https://schema.org',
          '@type': 'Service',
          name: meta.h1,
          description: meta.description,
          areaServed: 'SA',
          provider: { '@type': 'Organization', name: 'Haramain Ride' },
        }],
      });
    }
    if (!isPlatformBrowser(inject(PLATFORM_ID))) return;
    this.api.vehicle(slug).subscribe({
      next: (row) => {
        this.vehicle.set(row);
        this.shot.set(row.exteriorImage);
      },
      error: () => this.missing.set(true),
    });
  }

  interiorAlt(): string {
    const slug = this.vehicle()?.slug ?? '';
    return vehicleSeo[slug]?.[this.lang()]?.altInterior || 'Vehicle interior';
  }
}
