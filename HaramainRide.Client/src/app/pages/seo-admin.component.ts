import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApiService } from '../core/api.service';

@Component({
  selector: 'app-seo-admin',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './seo-admin.component.html',
})
export class SeoAdminComponent {
  private readonly api = inject(ApiService);
  private readonly fb = inject(FormBuilder);
  readonly audit = signal<{ pageUrl: string; languageCode: string; problems: string[] }[]>([]);
  readonly message = signal('');
  readonly form = this.fb.nonNullable.group({
    pageUrl: ['/en/umrah-transportation-saudi-arabia'],
    languageCode: ['en'],
    pageTitle: [''],
    metaDescription: [''],
    canonicalUrl: [''],
    robotsDirective: ['index, follow'],
    h1: [''],
    openGraphTitle: [''],
    openGraphDescription: [''],
    openGraphImage: [''],
    schemaJson: [''],
    includeInSitemap: [true],
    isPublished: [true],
  });

  constructor() {
    this.api.seoAudit().subscribe({ next: (rows) => this.audit.set(rows), error: () => this.audit.set([]) });
  }

  save() {
    this.api.saveSeo(this.form.getRawValue()).subscribe({
      next: () => this.message.set('SEO record saved. Scripts are rejected.'),
      error: (err) => this.message.set(err?.error?.title || 'Could not save SEO metadata.'),
    });
  }
}
