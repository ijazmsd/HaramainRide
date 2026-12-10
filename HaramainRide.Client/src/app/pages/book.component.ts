import { isPlatformBrowser } from '@angular/common';
import { Component, PLATFORM_ID, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ApiService } from '../core/api.service';
import { City, Vehicle } from '../core/models';

@Component({
  selector: 'app-book',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './book.component.html',
})
export class BookComponent {
  private readonly api = inject(ApiService);
  private readonly fb = inject(FormBuilder);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  readonly cities = signal<City[]>([]);
  readonly vehicles = signal<Vehicle[]>([]);
  readonly error = signal('');
  readonly busy = signal(false);
  readonly form = this.fb.nonNullable.group({
    fleetVehicleId: [''],
    pickupCity: ['', Validators.required],
    pickupLocation: ['', Validators.required],
    dropoffCity: ['', Validators.required],
    dropoffLocation: ['', Validators.required],
    pickupType: ['Airport'],
    journeyType: ['OneWay'],
    pickupDate: ['', Validators.required],
    pickupTime: ['', Validators.required],
    returnDate: [''],
    flightNumber: [''],
    hotelName: [''],
    adults: [1, [Validators.required, Validators.min(1)]],
    children: [0, Validators.min(0)],
    infants: [0, Validators.min(0)],
    luggage: [1, Validators.min(0)],
    specialRequirements: [''],
    fullName: ['', Validators.required],
    country: [''],
    dialCode: ['+966'],
    mobile: ['', Validators.required],
    whatsAppNumber: [''],
    email: ['', [Validators.required, Validators.email]],
    preferredLanguage: ['en'],
    notes: [''],
  });

  constructor() {
    if (!isPlatformBrowser(inject(PLATFORM_ID))) return;
    this.api.cities().subscribe({ next: (rows) => this.cities.set(rows) });
    this.api.vehicles().subscribe({
      next: (rows) => {
        this.vehicles.set(rows);
        const slug = this.route.snapshot.queryParamMap.get('vehicle');
        const match = rows.find((vehicle) => vehicle.slug === slug);
        if (match) this.form.controls.fleetVehicleId.setValue(match.id);
      },
    });
  }

  submit() {
    this.error.set('');
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.error.set('Please complete the required fields.');
      return;
    }
    const value = this.form.getRawValue();
    const chosen = this.vehicles().find((vehicle) => vehicle.id === value.fleetVehicleId);
    const seats = value.adults + value.children + value.infants;
    if (chosen && seats > chosen.passengerMax) {
      this.error.set(`This vehicle is configured for at most ${chosen.passengerMax} passengers.`);
      return;
    }
    if (chosen?.luggageCapacity != null && value.luggage > chosen.luggageCapacity) {
      this.error.set(`This vehicle is configured for at most ${chosen.luggageCapacity} pieces of luggage.`);
      return;
    }
    this.busy.set(true);
    this.api
      .createBooking({
        ...value,
        fleetVehicleId: value.fleetVehicleId || null,
        returnDate: value.journeyType === 'Return' ? value.returnDate || null : null,
        pickupTime: value.pickupTime.length === 5 ? `${value.pickupTime}:00` : value.pickupTime,
      })
      .subscribe({
        next: (booking) => {
          sessionStorage.setItem('haramain.booking', JSON.stringify(booking));
          void this.router.navigate(['/confirmation', booking.reference]);
        },
        error: (err) => {
          this.busy.set(false);
          this.error.set(err?.error?.title || 'The request was not saved.');
        },
      });
  }
}
