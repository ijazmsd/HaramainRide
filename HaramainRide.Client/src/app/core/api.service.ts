import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../environments/environment';
import { Booking, City, DashboardStats, Paged, RouteItem, Vehicle, WhatsAppSettings } from './models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);
  private readonly base = environment.apiBaseUrl;

  vehicles() {
    return this.http.get<Vehicle[]>(`${this.base}/api/vehicles`);
  }

  vehicle(slug: string) {
    return this.http.get<Vehicle>(`${this.base}/api/vehicles/${slug}`);
  }

  cities() {
    return this.http.get<City[]>(`${this.base}/api/catalog/cities`);
  }

  routes() {
    return this.http.get<RouteItem[]>(`${this.base}/api/catalog/routes`);
  }

  whatsApp() {
    return this.http.get<WhatsAppSettings>(`${this.base}/api/settings/whatsapp`);
  }

  createBooking(body: unknown) {
    return this.http.post<Booking>(`${this.base}/api/bookings`, body);
  }

  myBookings() {
    return this.http.get<Booking[]>(`${this.base}/api/bookings/mine`);
  }

  booking(reference: string) {
    return this.http.get<Booking>(`${this.base}/api/bookings/${reference}`);
  }

  requestCancellation(reference: string, note: string) {
    return this.http.post<Booking>(`${this.base}/api/bookings/${reference}/cancellation`, { note });
  }

  adminBookings(page = 1, status = '') {
    let params = new HttpParams().set('page', page);
    if (status) params = params.set('status', status);
    return this.http.get<Paged<Booking>>(`${this.base}/api/bookings`, { params });
  }

  updateBookingStatus(reference: string, body: unknown) {
    return this.http.put<Booking>(`${this.base}/api/bookings/${reference}/status`, body);
  }

  stats() {
    return this.http.get<DashboardStats>(`${this.base}/api/operations/stats`);
  }

  partners() {
    return this.http.get<Record<string, string>[]>(`${this.base}/api/partners`);
  }

  saveWhatsApp(body: WhatsAppSettings) {
    return this.http.put<WhatsAppSettings>(`${this.base}/api/settings/whatsapp`, body);
  }

  guides(lang: string) {
    return this.http.get<{ slug: string; title: string; summary: string }[]>(`${this.base}/api/seo/guides`, { params: { lang } });
  }

  guide(lang: string, slug: string) {
    return this.http.get<{ slug: string; title: string; summary: string; body: string }>(`${this.base}/api/seo/guides/${slug}`, { params: { lang } });
  }

  seoAudit() {
    return this.http.get<{ pageUrl: string; languageCode: string; problems: string[] }[]>(`${this.base}/api/seo/audit`);
  }

  saveSeo(body: unknown) {
    return this.http.post(`${this.base}/api/seo`, body);
  }
}

