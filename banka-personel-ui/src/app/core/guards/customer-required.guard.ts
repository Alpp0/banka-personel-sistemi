import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { CustomerContextService } from '../services/customer-context';

export const customerRequiredGuard: CanActivateFn = () => {
  const customerContext = inject(CustomerContextService);
  const router = inject(Router);

  if (customerContext.hasCustomer()) {
    return true;
  }

  return router.createUrlTree(['/dashboard/musteri/yeni']);
};
