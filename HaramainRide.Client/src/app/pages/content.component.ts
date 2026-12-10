import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';

const pages: Record<string, { title: string; body: string[] }> = {
  about: {
    title: 'About Haramain Ride',
    body: [
      'Haramain Ride arranges private transportation in Saudi Arabia for travellers who want the ride organised before they land.',
      'The company works with licensed transport partners. It does not claim to operate its own fleet.',
      'A request stays pending until a verified partner confirms the vehicle and you accept the fare.',
    ],
  },
  contact: {
    title: 'Contact',
    body: [
      'Use the WhatsApp button once an administrator has saved the business number. You still press Send.',
      'You can also submit a ride request without creating an account.',
    ],
  },
  services: {
    title: 'Our services',
    body: [
      'Airport transfers, intercity journeys, and Umrah transportation in the cities an administrator has opened.',
      'Initial cities are Makkah, Jeddah, Madinah, Riyadh, Dammam, Al Khobar, Taif, and Yanbu.',
    ],
  },
  destinations: {
    title: 'Destinations',
    body: ['Makkah, Madinah, Jeddah, Riyadh, Dammam, Al Khobar, Taif, and Yanbu can be managed from the operations API.'],
  },
  airport: {
    title: 'Airport transfers',
    body: ['Share the flight number and terminal if you know it. A map duration is not a pickup promise. The booking stays pending until a partner confirms.'],
  },
  intercity: {
    title: 'Intercity transfers',
    body: ['Routes such as Jeddah to Madinah and Makkah to Madinah are quote requests unless an administrator has published a price.'],
  },
  umrah: {
    title: 'Umrah transportation',
    body: ['Family and group vehicles can be requested for Umrah travel. Capacity is checked against the vehicle you select. Availability is confirmed by a partner, not by this form.'],
  },
  privacy: {
    title: 'Privacy',
    body: ['We store the contact and journey details you submit so the desk can reply. Do not send card numbers. Payment provider keys stay on the server.'],
  },
  terms: {
    title: 'Terms',
    body: [
      'A booking request is an enquiry. It does not reserve a vehicle or confirm a price.',
      'Cancellation from My Bookings is a request. The desk records the outcome.',
      'Haramain Ride does not claim a transport licence or registration that has not actually been issued.',
    ],
  },
};

@Component({
  selector: 'app-content',
  template: `<section class="wrap narrow"><h1>{{ page.title }}</h1>@for (paragraph of page.body; track paragraph) { <p>{{ paragraph }}</p> }</section>`,
})
export class ContentComponent {
  readonly page = pages[inject(ActivatedRoute).snapshot.data['page'] as string] ?? pages['about'];
}
