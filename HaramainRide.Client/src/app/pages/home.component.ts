import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ApiService } from '../core/api.service';
import { RouteItem, Vehicle } from '../core/models';

@Component({
  selector: 'app-home',
  imports: [RouterLink],
  templateUrl: './home.component.html',
})
export class HomeComponent {
  private readonly api = inject(ApiService);
  readonly vehicles = signal<Vehicle[]>([]);
  readonly routes = signal<RouteItem[]>([]);

  constructor() {
    this.api.vehicles().subscribe({ next: (rows) => this.vehicles.set(rows), error: () => this.vehicles.set([]) });
    this.api.routes().subscribe({ next: (rows) => this.routes.set(rows), error: () => this.routes.set([]) });
  }
}
