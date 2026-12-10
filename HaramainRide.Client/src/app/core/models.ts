export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  accessTokenExpiresAt: string;
  role: string;
  fullName: string;
  email: string;
}

export interface Vehicle {
  id: string;
  slug: string;
  name: string;
  brand: string;
  model: string;
  category: string;
  passengerMin: number;
  passengerMax: number;
  luggageCapacity: number | null;
  description: string;
  suitableFor: string;
  exteriorImage: string;
  interiorImages: string[];
  features: string[];
  credits: { label: string; author: string; license: string; source: string }[];
  startingPrice: number | null;
  isActive: boolean;
  displayOrder: number;
}

export interface City {
  id: string;
  name: string;
  isActive: boolean;
}

export interface RouteItem {
  id: string;
  name: string;
  slug: string;
  fromCity: string;
  toCity: string;
  summary: string;
  publishedFromPrice: number | null;
}

export interface Booking {
  id: string;
  reference: string;
  status: string;
  vehicleName: string;
  pickupCity: string;
  pickupLocation: string;
  dropoffCity: string;
  dropoffLocation: string;
  pickupDate: string;
  pickupTime: string;
  adults: number;
  children: number;
  infants: number;
  luggage: number;
  quotedPrice: number | null;
  currency: string;
  cancellationRequested: boolean;
  fullName: string;
  email: string;
  createdAt: string;
}

export interface WhatsAppSettings {
  businessNumber: string;
  welcomeMessage: string;
  bookingIntro: string;
  supportMessage: string;
}

export interface Paged<T> {
  items: T[];
  total: number;
  page: number;
  pageSize: number;
}

export interface DashboardStats {
  totalBookings: number;
  pending: number;
  confirmed: number;
  completed: number;
  cancelled: number;
  quotedTotal: number;
  partners: number;
  customers: number;
}
