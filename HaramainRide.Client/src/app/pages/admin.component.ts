import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { ApiService } from '../core/api.service';
import { Booking, DashboardStats } from '../core/models';

@Component({
  selector: 'app-admin',
  imports: [ReactiveFormsModule],
  templateUrl: './admin.component.html',
})
export class AdminComponent {
  private readonly api = inject(ApiService);
  private readonly fb = inject(FormBuilder);
  readonly stats = signal<DashboardStats | null>(null);
  readonly bookings = signal<Booking[]>([]);
  readonly partners = signal<Record<string, string>[]>([]);
  readonly message = signal('');
  readonly whatsApp = this.fb.nonNullable.group({
    businessNumber: [''],
    welcomeMessage: [''],
    bookingIntro: [''],
    supportMessage: [''],
  });
  readonly quote = this.fb.nonNullable.group({ reference: [''], status: ['UnderReview'], quotedPrice: [''] });

  constructor() {
    this.api.stats().subscribe({ next: (row) => this.stats.set(row) });
    this.api.adminBookings().subscribe({ next: (page) => this.bookings.set(page.items) });
    this.api.partners().subscribe({ next: (rows) => this.partners.set(rows) });
    this.api.whatsApp().subscribe({ next: (row) => this.whatsApp.patchValue(row) });
  }

  saveWhatsApp() {
    this.api.saveWhatsApp(this.whatsApp.getRawValue()).subscribe({
      next: () => this.message.set('WhatsApp settings saved.'),
      error: (err) => this.message.set(err?.error?.title || 'Could not save WhatsApp settings.'),
    });
  }

  saveStatus() {
    const value = this.quote.getRawValue();
    this.api
      .updateBookingStatus(value.reference, {
        status: value.status,
        partnerId: null,
        driverId: null,
        quotedPrice: value.quotedPrice ? Number(value.quotedPrice) : null,
        note: 'Updated from the operations desk',
      })
      .subscribe({
        next: () => {
          this.message.set('Booking updated. Confirmation still requires the customer to accept the fare.');
          this.api.adminBookings().subscribe({ next: (page) => this.bookings.set(page.items) });
        },
        error: (err) => this.message.set(err?.error?.title || 'Could not update the booking.'),
      });
  }
}
