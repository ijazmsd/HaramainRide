import { isPlatformBrowser } from '@angular/common';
import { Component, PLATFORM_ID, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ApiService } from '../core/api.service';
import { isLang } from '../core/seo/catalog';
import { SeoService } from '../core/seo/seo.service';

@Component({
  selector: 'app-guide',
  imports: [RouterLink],
  template: `<section class="wrap narrow">@if (missing()) { <h1>Guide not published</h1> } @else if (guide(); as item) { <h1>{{ item.title }}</h1><p>{{ item.summary }}</p>@for (paragraph of paragraphs(); track paragraph) { <p>{{ paragraph }}</p> } } @else { <p>Loading</p> }<p><a [routerLink]="['/', lang(), 'guides']">Guides</a></p></section>`,
})
export class GuideComponent {
  private readonly api = inject(ApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly seo = inject(SeoService);
  readonly guide = signal<{ title: string; summary: string; body: string } | null>(null);
  readonly missing = signal(false);
  readonly lang = signal(isLang(this.route.snapshot.paramMap.get('lang')) ? this.route.snapshot.paramMap.get('lang')! : 'en');
  readonly paragraphs = signal<string[]>([]);

  constructor() {
    const slug = this.route.snapshot.paramMap.get('slug') ?? '';
    this.seo.apply(isLang(this.lang()) ? this.lang() as 'en' : 'en', null, `/${this.lang()}/guides/${slug}`, { noindex: true });
    if (!isPlatformBrowser(inject(PLATFORM_ID))) return;
    this.api.guide(this.lang(), slug).subscribe({
      next: (row) => {
        this.guide.set(row);
        this.paragraphs.set(row.body.split(/\n+/).filter(Boolean));
        this.seo.apply(isLang(this.lang()) ? this.lang() as 'en' : 'en', null, `/${this.lang()}/guides/${slug}`, {
          title: row.title,
          description: row.summary,
        });
      },
      error: () => this.missing.set(true),
    });
  }
}
