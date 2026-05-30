import { inject } from '@angular/core';
import { Router, CanActivateFn, ActivatedRouteSnapshot, RouterStateSnapshot } from '@angular/router';
import { AuthService } from '../services/auth.service';

/**
 * Функциональный Auth Guard
 * Проверяет наличие аутентификации перед доступом к защищённым маршрутам
 */
export const authGuard: CanActivateFn = (
  route: ActivatedRouteSnapshot,
  state: RouterStateSnapshot
) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  // Проверяем, авторизован ли пользователь
  if (authService.isAuthenticated()) {
    return true;
  }

  // Если не авторизован, перенаправляем на страницу входа
  router.navigate(['/login'], { queryParams: { returnUrl: state.url } });
  return false;
};
