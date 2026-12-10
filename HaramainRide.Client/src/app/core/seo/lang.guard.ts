import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { isLang } from './catalog';

export const langGuard: CanActivateFn = (route) => {
  if (isLang(route.paramMap.get('lang'))) return true;
  return inject(Router).createUrlTree(['/en']);
};
