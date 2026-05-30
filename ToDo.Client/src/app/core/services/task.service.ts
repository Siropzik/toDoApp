import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { tap } from 'rxjs/operators';
import {
  ToDoTask,
  TaskCategory,
  PaginatedResult,
  CreateTaskRequest,
  UpdateTaskRequest,
  TaskStats,
} from '../models/task.models';

@Injectable({
  providedIn: 'root'
})
export class TaskService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'http://localhost:5062/api/tasks';
  private readonly categoriesUrl = 'http://localhost:5062/api/categories';

  // ============ СИГНАЛЫ СОСТОЯНИЯ ============
  readonly tasks = signal<ToDoTask[]>([]);
  readonly isLoadingTasks = signal(false);
  readonly tasksError = signal<string | null>(null);

  readonly categories = signal<TaskCategory[]>([]);
  readonly isLoadingCategories = signal(false);

  // Статистика
  readonly taskStats = signal<TaskStats>({ totalCount: 0, completedCount: 0, pendingCount: 0 });

  // Пагинация и фильтры
  readonly currentPage = signal(1);
  readonly pageSize = signal(10);
  readonly totalItems = signal(0);
  readonly totalPages = signal(0);
  readonly searchQuery = signal<string>('');

  // Сигналы для фильтрации по категории и сортировки
  readonly selectedCategoryId = signal<number | null>(null);
  readonly sortBy = signal<string>('createdAt');
  readonly sortOrder = signal<'asc' | 'desc'>('desc');

  // ============ COMPUTED СИГНАЛЫ ============
  readonly completedTasks = computed(() => this.taskStats().completedCount);
  readonly pendingTasks = computed(() => this.taskStats().pendingCount);
  readonly totalTasksCount = computed(() => this.taskStats().totalCount);
  readonly completionPercentage = computed(() => {
    const total = this.totalTasksCount();
    return total === 0 ? 0 : Math.round((this.completedTasks() / total) * 100);
  });

  constructor() { }

  // ============ МЕТОДЫ ============

  /**
   * Загрузить категории
   */
  loadCategories(): Observable<TaskCategory[]> {
    this.isLoadingCategories.set(true);
    return this.http.get<TaskCategory[]>(this.categoriesUrl).pipe(
      tap(categories => {
        this.categories.set(categories);
        this.isLoadingCategories.set(false);
      })
    );
  }

  /**
   * Получить список задач с пагинацией, фильтрацией и сортировкой
   */
  getTasks(): Observable<PaginatedResult<ToDoTask>> {
    this.isLoadingTasks.set(true);
    this.tasksError.set(null);

    // Формируем HttpParams из текущих значений сигналов
    let params = new HttpParams()
      .set('pageNumber', this.currentPage().toString())
      .set('pageSize', this.pageSize().toString());

    // Добавляем searchQuery если он не пустой
    const searchQuery = this.searchQuery();
    if (searchQuery && searchQuery.trim()) {
      params = params.set('searchQuery', searchQuery);
    }

    // Добавляем categoryId если он выбран
    const categoryId = this.selectedCategoryId();
    if (categoryId !== null) {
      params = params.set('categoryId', categoryId.toString());
    }

    // Добавляем параметры сортировки
    params = params.set('sortBy', this.sortBy());
    params = params.set('sortOrder', this.sortOrder());

    return this.http.get<PaginatedResult<ToDoTask>>(`${this.apiUrl}`, { params }).pipe(
      tap(result => {
        this.tasks.set(result.items);
        this.totalItems.set(result.totalItems);
        this.totalPages.set(result.totalPages);
        this.currentPage.set(result.pageNumber);
        this.pageSize.set(result.pageSize);
        this.isLoadingTasks.set(false);
      }),
      tap({
        error: (err) => {
          this.tasksError.set(err?.error?.message || 'Ошибка при загрузке задач');
          this.isLoadingTasks.set(false);
        }
      })
    );
  }

  /**
   * Создать задачу
   */
  createTask(request: CreateTaskRequest): Observable<ToDoTask> {
    this.tasksError.set(null);
    return this.http.post<ToDoTask>(this.apiUrl, request).pipe(
      tap(newTask => {
        this.tasks.set([newTask, ...this.tasks()]);
      })
    );
  }

  /**
   * Переключить статус (выполняет PUT под капотом, так как нет PATCH)
   */
  toggleTaskStatus(id: number, isCompleted: boolean): Observable<ToDoTask> {
    const task = this.tasks().find(t => t.id === id);
    const request: UpdateTaskRequest = {
      title: task?.title || '',
      description: task?.description,
      categoryId: task?.categoryId,
      dueDate: task?.dueDate,
      isCompleted: isCompleted
    };

    return this.http.put<ToDoTask>(`${this.apiUrl}/${id}`, request).pipe(
      tap(updatedTask => {
        const current = this.tasks();
        const index = current.findIndex(t => t.id === id);
        if (index !== -1) {
          const updated = [...current];
          updated[index] = updatedTask;
          this.tasks.set(updated);
        }
      })
    );
  }

  /**
   * Обновить только название задачи
   */
  updateTaskTitle(id: number, title: string): Observable<ToDoTask> {
    return this.http.patch<ToDoTask>(`${this.apiUrl}/${id}/title`, { title }).pipe(
      tap(updatedTask => {
        const current = this.tasks();
        const index = current.findIndex(t => t.id === id);
        if (index !== -1) {
          const updated = [...current];
          updated[index] = updatedTask;
          this.tasks.set(updated);
        }
      })
    );
  }

  /**
   * Удалить задачу
   */
  deleteTask(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`).pipe(
      tap(() => {
        this.tasks.set(this.tasks().filter(t => t.id !== id));
      })
    );
  }

  clearError(): void {
    this.tasksError.set(null);
  }

  /**
   * Получить статистику задач
   */
  getTaskStats(): Observable<TaskStats> {
    return this.http.get<TaskStats>(`${this.apiUrl}/stats`).pipe(
      tap(stats => {
        this.taskStats.set(stats);
      })
    );
  }
}
