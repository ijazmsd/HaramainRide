import { Routes } from '@angular/router';
import { adminGuard, authGuard } from './core/auth.guard';
import { ShellComponent } from './layout/shell.component';
import { AccountComponent, AuthComponent, ConfirmationComponent } from './pages/account.component';
import { AdminComponent } from './pages/admin.component';
import { SeoAdminComponent } from './pages/seo-admin.component';
import { BookComponent } from './pages/book.component';
import { LandingComponent, NotFoundComponent } from './pages/landing.component';
import { GuideComponent } from './pages/guide.component';
import { VehicleDetailComponent, VehiclesComponent } from './pages/vehicles.component';
import { langGuard } from './core/seo/lang.guard';

export const routes: Routes = [
  {
    path: '',
    component: ShellComponent,
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'en' },
      { path: 'login', component: AuthComponent },
      { path: 'register', component: AuthComponent },
      { path: 'account', component: AccountComponent, canActivate: [authGuard] },
      { path: 'admin', component: AdminComponent, canActivate: [adminGuard] },
      { path: 'admin/seo', component: SeoAdminComponent, canActivate: [adminGuard] },
      {
        path: ':lang',
        canActivate: [langGuard],
        children: [
          { path: '', component: LandingComponent },
          { path: 'book', component: BookComponent },
          { path: 'vehicles', component: VehiclesComponent },
          { path: 'vehicles/:slug', component: VehicleDetailComponent },
          { path: 'confirmation/:ref', component: ConfirmationComponent },
          { path: 'guides', component: LandingComponent, data: { guides: true } },
          { path: 'guides/:slug', component: GuideComponent },
          { path: ':page', component: LandingComponent },
        ],
      },
      { path: '**', component: NotFoundComponent },
    ],
  },
];
