import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { tap, finalize, shareReplay } from 'rxjs/operators';
import { AuthUser, AuthResponse, LoginRequest, RegisterRequest } from '../models/auth.models';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'http://localhost:5062/api/auth';

  // Внутреннее состояние (токен хранится только в оперативной памяти)
  private accessToken: string | null = null;

  // Поток для конкурентных запросов обновления (препятствует дублированию вызовов /refresh)
  private refreshInProgress$: Observable<AuthResponse> | null = null;

  // Публичный реактивный стейт на Signals
  readonly currentUser = signal<AuthUser | null>(null);
  readonly isAuthenticated = computed(() => !!this.currentUser());

  /**
   * Регистрация нового пользователя
   */
  register(dto: RegisterRequest): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.apiUrl}/register`, dto);
  }

  /**
   * Авторизация пользователя
   * Устанавливает куку с Refresh Token автоматически (на стороне браузера)
   */
  login(dto: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/login`, dto, {
      withCredentials: true // Позволяет браузеру получить и сохранить HttpOnly куку
    }).pipe(
      tap(response => {
        this.accessToken = response.token;
        this.currentUser.set({ email: response.email });
      })
    );
  }

  /**
   * Обновление пары токенов
   * Отправляет истекший Access Token в теле запроса, а Refresh Token улетает в куках.
   * shareReplay(1) гарантирует, что параллельные запросы 401 разделят один вызов к серверу.
   */
  refresh(): Observable<AuthResponse> {
    // Если запрос на обновление уже выполняется — отдаем текущий поток
    if (this.refreshInProgress$) {
      return this.refreshInProgress$;
    }

    const body = { token: this.accessToken || '' };

    this.refreshInProgress$ = this.http.post<AuthResponse>(`${this.apiUrl}/refresh`, body, {
      withCredentials: true // Автоматически прикрепляет куку с Refresh Token к запросу
    }).pipe(
      tap({
        next: response => {
          this.accessToken = response.token;
          this.currentUser.set({ email: response.email });
        },
        error: () => {
          // При ошибке (токен истек или скомпрометирован) сбрасываем сессию
          this.clearSession();
        }
      }),
      shareReplay(1), // Раздает один и тот же результат всем подписчикам
      finalize(() => {
        // Очищаем поток после завершения, чтобы при следующем истечении Access Token пошел новый запрос
        this.refreshInProgress$ = null;
      })
    );

    return this.refreshInProgress$;
  }

  /**
   * Выход из системы
   * Отзывает Refresh Token в базе данных и очищает куку
   */
  logout(): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/logout`, {}, {
      withCredentials: true // Кука будет отправлена на бэкенд для отзыва
    }).pipe(
      finalize(() => {
        this.clearSession();
      })
    );
  }

  /**
   * Возвращает текущий Access Token (для интерцептора)
   */
  getAccessToken(): string | null {
    return this.accessToken;
  }

  /**
   * Очистка сессии (сброс сигналов и токена)
   */
  clearSession(): void {
    this.accessToken = null;
    this.currentUser.set(null);
  }
}
