import { DOCUMENT } from '@angular/common';
import { Injectable, inject } from '@angular/core';
import { Meta, Title } from '@angular/platform-browser';
import { environment } from '../../../environments/environment';
import { Lang, SeoEntry, languages, pageUrl } from './catalog';

@Injectable({ providedIn: 'root' })
export class SeoService {
  private readonly title = inject(Title);
  private readonly meta = inject(Meta);
  private readonly document = inject(DOCUMENT);

  siteUrl(): string {
    const url = environment.siteUrl.replace(/\/$/, '');
    return url.includes('DOMAIN_NAME') ? 'https://DOMAIN_NAME' : url;
  }

  apply(lang: Lang, page: SeoEntry | null, path: string, options?: { noindex?: boolean; title?: string; description?: string; jsonLd?: Record<string, unknown>[] }) {
    const copy = page?.copy[lang];
    const pageTitle = options?.title || copy?.title || 'Haramain Ride';
    const description = options?.description || copy?.description || 'Request private transportation in Saudi Arabia. A booking stays pending until a verified partner confirms it.';
    this.title.setTitle(pageTitle);
    this.meta.updateTag({ name: 'description', content: description });
    this.meta.updateTag({ property: 'og:title', content: pageTitle });
    this.meta.updateTag({ property: 'og:description', content: description });
    this.meta.updateTag({ property: 'og:type', content: 'website' });
    this.meta.updateTag({ name: 'twitter:card', content: 'summary_large_image' });
    this.meta.updateTag({ name: 'twitter:title', content: pageTitle });
    this.meta.updateTag({ name: 'twitter:description', content: description });
    const canonical = `${this.siteUrl()}${path}`;
    this.meta.updateTag({ property: 'og:url', content: canonical });
    this.setLink('canonical', canonical);
    const robots = options?.noindex || page?.index === false ? 'noindex, follow' : 'index, follow';
    this.meta.updateTag({ name: 'robots', content: robots });
    this.document.documentElement.lang = lang;
    this.document.documentElement.dir = lang === 'ar' || lang === 'ur' ? 'rtl' : 'ltr';
    this.clearHreflang();
    if (page) {
      for (const item of languages) {
        this.addHreflang(item.code, `${this.siteUrl()}${pageUrl(item.code, page)}`);
      }
      this.addHreflang('x-default', `${this.siteUrl()}${pageUrl('en', page)}`);
    }
    const graph: Record<string, unknown>[] = options?.jsonLd ?? (page ? [this.webPage(pageTitle, description, canonical), this.breadcrumb(lang, page, canonical)] : []);
    if (page?.copy[lang].faqs.length) {
      graph.push({
        '@context': 'https://schema.org',
        '@type': 'FAQPage',
        mainEntity: page.copy[lang].faqs.map((faq) => ({
          '@type': 'Question',
          name: faq.q,
          acceptedAnswer: { '@type': 'Answer', text: faq.a },
        })),
      });
    }
    this.setJsonLd(graph);
  }

  private webPage(name: string, description: string, url: string): Record<string, unknown> {
    return {
      '@context': 'https://schema.org',
      '@type': 'WebPage',
      name,
      description,
      url,
      isPartOf: { '@type': 'WebSite', name: 'Haramain Ride', url: this.siteUrl() },
      publisher: { '@type': 'Organization', name: 'Haramain Ride', url: this.siteUrl(), slogan: 'Your Journey, Our Responsibility.' },
    };
  }

  private breadcrumb(lang: Lang, page: SeoEntry, url: string): Record<string, unknown> {
    return {
      '@context': 'https://schema.org',
      '@type': 'BreadcrumbList',
      itemListElement: [
        { '@type': 'ListItem', position: 1, name: 'Haramain Ride', item: `${this.siteUrl()}/${lang}` },
        { '@type': 'ListItem', position: 2, name: page.copy[lang].h1, item: url },
      ],
    };
  }

  private setLink(rel: string, href: string) {
    let link = this.document.head.querySelector<HTMLLinkElement>(`link[rel="${rel}"]`);
    if (!link) {
      link = this.document.createElement('link');
      link.rel = rel;
      this.document.head.appendChild(link);
    }
    link.href = href;
  }

  private clearHreflang() {
    this.document.head.querySelectorAll('link[rel="alternate"][hreflang]').forEach((node) => node.remove());
  }

  private addHreflang(hreflang: string, href: string) {
    const link = this.document.createElement('link');
    link.rel = 'alternate';
    link.hreflang = hreflang;
    link.href = href;
    this.document.head.appendChild(link);
  }

  private setJsonLd(graph: Record<string, unknown>[]) {
    let script = this.document.head.querySelector<HTMLScriptElement>('#seo-jsonld');
    if (!script) {
      script = this.document.createElement('script');
      script.id = 'seo-jsonld';
      script.type = 'application/ld+json';
      this.document.head.appendChild(script);
    }
    script.textContent = JSON.stringify(graph);
  }
}
