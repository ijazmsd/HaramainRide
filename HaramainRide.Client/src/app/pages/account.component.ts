import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ActivatedRoute } from '@angular/router';
import { ApiService } from '../core/api.service';
import { AuthService } from '../core/auth.service';
import { Booking } from '../core/models';

@Component({
  selector: 'app-auth',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './auth.component.html',
})
export class AuthComponent {
  private readonly auth = inject(AuthService);
  private readonly fb = inject(FormBuilder);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  readonly error = signal('');
  readonly form = this.fb.nonNullable.group({ fullName: [''], email: [''], password: [''] });
  readonly mode = this.route.snapshot.url[0]?.path === 'register' ? 'register' : 'login';

  submit() {
    const value = this.form.getRawValue();
    const call = this.mode === 'register'
      ? this.auth.register(value.fullName, value.email, value.password)
      : this.auth.login(value.email, value.password);
    call.subscribe({
      next: (response) => {
        this.auth.save(response);
        void this.router.navigateByUrl(response.role === 'Admin' ? '/admin' : '/account');
      },
      error: (err) => this.error.set(err?.error?.title || 'Sign-in failed.'),
    });
  }
}

@Component({
  selector: 'app-account',
  imports: [ReactiveFormsModule],
  templateUrl: './account.component.html',
})
export class AccountComponent {
  private readonly api = inject(ApiService);
  private readonly fb = inject(FormBuilder);
  readonly bookings = signal<Booking[]>([]);
  readonly message = signal('');
  readonly note = this.fb.nonNullable.control('');

  constructor() {
    this.api.myBookings().subscribe({ next: (rows) => this.bookings.set(rows) });
  }

  cancel(reference: string) {
    this.api.requestCancellation(reference, this.note.value || 'Please cancel this request.').subscribe({
      next: () => {
        this.message.set('Cancellation requested. It is not cancelled until the desk confirms.');
        this.api.myBookings().subscribe({ next: (rows) => this.bookings.set(rows) });
      },
      error: (err) => this.message.set(err?.error?.title || 'Could not request cancellation.'),
    });
  }
}

@Component({
  selector: 'app-confirmation',
  template: `<section class="wrap narrow"><h1>Request received</h1><p>Reference <strong>{{ reference }}</strong>. Status is Pending. Nothing is reserved yet.</p><p>Need assistance? Open WhatsApp and press Send yourself. The message is not sent automatically.</p></section>`,
})
export class ConfirmationComponent {
  readonly reference = inject(ActivatedRoute).snapshot.paramMap.get('ref') ?? '';
}
