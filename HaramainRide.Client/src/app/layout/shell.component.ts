import { isPlatformBrowser } from '@angular/common';
import { Component, PLATFORM_ID, inject, signal } from '@angular/core';
import { NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { filter } from 'rxjs';
import { ApiService } from '../core/api.service';
import { AuthService } from '../core/auth.service';
import { WhatsAppSettings } from '../core/models';
import { Lang, findPage, findPageBySlug, isLang, languages, pageUrl } from '../core/seo/catalog';
import { environment } from '../../environments/environment';

@Component({
  selector: 'app-shell',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './shell.component.html',
})
export class ShellComponent {
  readonly auth = inject(AuthService);
  readonly languages = languages;
  private readonly api = inject(ApiService);
  private readonly router = inject(Router);
  private readonly browser = isPlatformBrowser(inject(PLATFORM_ID));
  readonly whatsApp = signal<WhatsAppSettings | null>(null);
  readonly menuOpen = signal(false);
  readonly lang = signal<Lang>('en');
  readonly consent = signal<string | null>(null);

  nav() {
    const lang = this.lang();
    const label = lang === 'ar'
      ? ['احجز', 'المركبات', 'المطار', 'العمرة', 'اتصل']
      : lang === 'ur'
        ? ['بکنگ', 'گاڑیاں', 'ایئرپورٹ', 'عمرہ', 'رابطہ']
        : lang === 'id'
          ? ['Pesan', 'Kendaraan', 'Bandara', 'Umrah', 'Kontak']
          : ['Book', 'Vehicles', 'Airport', 'Umrah', 'Contact'];
    return [
      { href: `/${lang}/book`, label: label[0] },
      { href: `/${lang}/vehicles`, label: label[1] },
      { href: pageUrl(lang, findPage('airport')!), label: label[2] },
      { href: pageUrl(lang, findPage('umrah')!), label: label[3] },
      { href: pageUrl(lang, findPage('contact')!), label: label[4] },
    ];
  }

  pagePath(id: string): string {
    const page = findPage(id);
    return page ? pageUrl(this.lang(), page) : `/${this.lang()}`;
  }

  go(code: string) {
    if (!isLang(code)) return;
    void this.router.navigateByUrl(this.href(code));
  }

  browserConsent(): boolean {
    return this.browser && this.consent() === null;
  }

  declineCookies() {
    localStorage.setItem('haramain.consent', 'declined');
    this.consent.set('declined');
  }

  whatsAppClick() {
    (window as unknown as { dataLayer?: unknown[] }).dataLayer?.push({ event: 'whatsapp_click' });
  }

  constructor() {
    if (this.browser) {
      this.consent.set(localStorage.getItem('haramain.consent'));
      this.api.whatsApp().subscribe({
        next: (settings) => this.whatsApp.set(settings),
        error: () => this.whatsApp.set(null),
      });
      this.track(this.router.url);
    }
    this.router.events.pipe(filter((event) => event instanceof NavigationEnd)).subscribe((event) => {
      const parts = event.urlAfterRedirects.split('?')[0].split('/').filter(Boolean);
      this.lang.set(isLang(parts[0]) ? parts[0] : 'en');
      if (this.browser) this.track(event.urlAfterRedirects);
    });
  }

  href(code: Lang): string {
    const parts = this.router.url.split('?')[0].split('/').filter(Boolean);
    const from = isLang(parts[0]) ? parts[0] : 'en';
    if (parts[1] === 'vehicles') return parts[2] ? `/${code}/vehicles/${parts[2]}` : `/${code}/vehicles`;
    if (parts[1] === 'book') return `/${code}/book`;
    if (parts[1] === 'guides' && !parts[2]) return `/${code}/guides`;
    const page = parts[1] ? findPageBySlug(from, decodeURIComponent(parts[1])) : findPageBySlug(from, '');
    const home = parts.length <= 1;
    if (home) return `/${code}`;
    return page ? pageUrl(code, page) : `/${code}`;
  }

  acceptCookies() {
    localStorage.setItem('haramain.consent', 'accepted');
    this.consent.set('accepted');
    this.loadAnalytics();
  }

  chatUrl(): string | null {
    const number = this.whatsApp()?.businessNumber ?? '';
    if (!number) return null;
    const text = encodeURIComponent(this.whatsApp()?.welcomeMessage || 'Hello Haramain Ride!');
    return `https://wa.me/${number}?text=${text}`;
  }

  private track(url: string) {
    const payload = { event: 'page_view', page: url };
    (window as unknown as { dataLayer?: unknown[] }).dataLayer?.push(payload);
  }

  private loadAnalytics() {
    const ga = environment.ga4MeasurementId;
    const gtm = environment.gtmContainerId;
    if (/^G-[A-Z0-9]+$/.test(ga)) {
      const script = document.createElement('script');
      script.src = `https://www.googletagmanager.com/gtag/js?id=${ga}`;
      script.async = true;
      document.head.appendChild(script);
      const inline = document.createElement('script');
      inline.text = `window.dataLayer=window.dataLayer||[];function gtag(){dataLayer.push(arguments);}gtag('js',new Date());gtag('config','${ga}');`;
      document.head.appendChild(inline);
    }
    if (/^GTM-[A-Z0-9]+$/.test(gtm)) {
      const script = document.createElement('script');
      script.text = `(function(w,d,s,l,i){w[l]=w[l]||[];w[l].push({'gtm.start':new Date().getTime(),event:'gtm.js'});var f=d.getElementsByTagName(s)[0],j=d.createElement(s);j.async=true;j.src='https://www.googletagmanager.com/gtm.js?id='+i;f.parentNode.insertBefore(j,f);})(window,document,'script','dataLayer','${gtm}');`;
      document.head.appendChild(script);
    }
  }
}
