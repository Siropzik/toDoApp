import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { catchError, switchMap } from 'rxjs/operators';
import { throwError } from 'rxjs';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  const token = authService.getAccessToken();

  let authReq = req;

  // Если JWT-токен присутствует в памяти, прикрепляем его к заголовкам
  if (token) {
    authReq = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
  }

  return next(authReq).pipe(
    catchError((error) => {
      // Перехватываем только ошибку 401 Unauthorized
      if (error instanceof HttpErrorResponse && error.status === 401) {
        
        // Запускаем процесс обновления. Благодаря shareReplay(1) в AuthService, 
        // параллельные запросы разделят один физический HTTP-вызов к /refresh.
        return authService.refresh().pipe(
          switchMap((response) => {
            // Повторяем исходный запрос с уже новым полученным токеном доступа
            const retriedReq = req.clone({
              setHeaders: {
                Authorization: `Bearer ${response.token}`
              }
            });
            return next(retriedReq);
          }),
          catchError((refreshError) => {
            // Если обновить токен не удалось (сессия истекла или скомпрометирована),
            // принудительно очищаем сессию на клиенте и отправляем на страницу входа
            authService.clearSession();
            router.navigate(['/login']);
            return throwError(() => refreshError);
          })
        );
      }

      // Все остальные ошибки пробрасываем дальше
      return throwError(() => error);
    })
  );
};
