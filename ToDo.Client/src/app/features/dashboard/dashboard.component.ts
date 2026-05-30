import { Component, inject, computed, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { TaskService } from '../../core/services/task.service';
import { AuthService } from '../../core/services/auth.service';
import { CategoryService } from '../../core/services/category.service';
import { ToDoTask } from '../../core/models/task.models';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {
  readonly taskService = inject(TaskService);
  readonly authService = inject(AuthService);
  readonly categoryService = inject(CategoryService);
  readonly router = inject(Router);

  // Сигналы от TaskService
  readonly tasks = this.taskService.tasks;
  readonly isLoadingTasks = this.taskService.isLoadingTasks;
  readonly tasksError = this.taskService.tasksError;
  readonly currentUser = this.authService.currentUser;

  // Статистика
  readonly completedTasks = this.taskService.completedTasks;
  readonly pendingTasks = this.taskService.pendingTasks;
  readonly completionPercentage = this.taskService.completionPercentage;

  // Состояние формы задачи
  readonly newTaskTitle = signal<string>('');
  readonly isCreatingTask = signal(false);
  readonly createTaskError = signal<string | null>(null);

  // Выбор категории при создании задачи (сигнал string для связывания с select)
  readonly selectedCategoryId = signal<string>('');

  // Фильтрация, сортировка и пагинация
  readonly currentPage = this.taskService.currentPage;
  readonly pageSize = this.taskService.pageSize;
  readonly totalPages = this.taskService.totalPages;
  readonly hasNextPage = computed(() => this.currentPage() < this.totalPages());
  readonly hasPreviousPage = computed(() => this.currentPage() > 1);
  readonly searchQuery = this.taskService.searchQuery;

  // Сигнал размера страницы для two-way binding [(ngModel)]
  readonly selectedPageSize = signal<number>(10);

  // Фильтр по категориям
  readonly selectedFilterCategoryId = signal<string>('');

  // Сортировка
  readonly sortBy = this.taskService.sortBy;
  readonly sortOrder = this.taskService.sortOrder;

  // Состояние управления категориями
  readonly newCategoryName = signal<string>('');
  readonly isEditingCategory = signal<Record<number, boolean>>({});
  readonly editCategoryName = signal<string>('');

  // Состояние управления задачами (редактирование названия)
  readonly isEditingTaskTitle = signal<Record<number, boolean>>({});
  readonly editTaskTitleName = signal<string>('');

  // Всплывающие уведомления (Toast Notifications)
  readonly toastMessage = signal<string | null>(null);
  readonly toastType = signal<'success' | 'danger'>('success');

  ngOnInit(): void {
    // Загружаем задачи и общую статистику
    this.taskService.getTasks().subscribe();
    this.taskService.getTaskStats().subscribe();

    // Загружаем категории
    this.categoryService.getCategories().subscribe({
      next: (data) => console.log('Категории успешно загружены:', data),
      error: (err) => console.error('Ошибка загрузки категорий:', err)
    });
  }

  /**
   * Отобразить уведомление
   */
  showToast(message: string, type: 'success' | 'danger' = 'success'): void {
    this.toastMessage.set(message);
    this.toastType.set(type);
    setTimeout(() => {
      this.toastMessage.set(null);
    }, 3000);
  }

  /**
   * Добавить новую задачу
   */
  addTask(): void {
    const title = this.newTaskTitle().trim();

    // Валидация
    if (!title) {
      this.createTaskError.set('Пожалуйста, введите название задачи');
      return;
    }

    if (title.length < 3) {
      this.createTaskError.set('Название задачи должно быть минимум 3 символа');
      return;
    }

    this.isCreatingTask.set(true);
    this.createTaskError.set(null);

    const categoryIdVal = this.selectedCategoryId();
    const categoryId = categoryIdVal ? parseInt(categoryIdVal, 10) : null;

    this.taskService.createTask({
      title,
      categoryId
    }).subscribe({
      next: () => {
        // Очищаем форму
        this.newTaskTitle.set('');
        this.selectedCategoryId.set('');
        this.isCreatingTask.set(false);
        this.showToast('Задача успешно создана!');
        // Перезагружаем список задач и статистику
        this.taskService.getTasks().subscribe();
        this.taskService.getTaskStats().subscribe();
      },
      error: (error) => {
        this.isCreatingTask.set(false);
        this.createTaskError.set(
          error?.error?.message || 'Ошибка при создании задачи'
        );
      }
    });
  }

  /**
   * Переключить статус задачи
   */
  toggleTaskStatus(task: ToDoTask): void {
    this.taskService.toggleTaskStatus(task.id, !task.isCompleted).subscribe({
      next: () => {
        this.showToast(task.isCompleted ? 'Задача возвращена в работу' : 'Задача выполнена!');
        this.taskService.getTaskStats().subscribe();
      },
      error: (error) => {
        this.showToast(error?.error?.message || 'Ошибка переключения статуса', 'danger');
      }
    });
  }

  /**
   * Задачи: начать редактирование названия
   */
  startEditTaskTitle(task: ToDoTask): void {
    this.isEditingTaskTitle.set({ [task.id]: true });
    this.editTaskTitleName.set(task.title);
  }

  /**
   * Задачи: сохранить название
   */
  saveTaskTitle(task: ToDoTask): void {
    const title = this.editTaskTitleName().trim();
    if (!title) {
      this.showToast('Название задачи не может быть пустым', 'danger');
      return;
    }
    if (title.length < 3) {
      this.showToast('Название задачи должно быть минимум 3 символа', 'danger');
      return;
    }

    this.taskService.updateTaskTitle(task.id, title).subscribe({
      next: () => {
        this.isEditingTaskTitle.set({});
        this.showToast('Название задачи успешно обновлено!');
        this.taskService.getTasks().subscribe();
      },
      error: (error) => {
        this.showToast(error?.error?.message || 'Ошибка обновления названия задачи', 'danger');
      }
    });
  }

  /**
   * Задачи: отмена редактирования названия
   */
  cancelEditTaskTitle(): void {
    this.isEditingTaskTitle.set({});
    this.editTaskTitleName.set('');
  }

  /**
   * Удалить задачу
   */
  deleteTask(taskId: number): void {
    if (confirm('Вы уверены, что хотите удалить эту задачу?')) {
      this.taskService.deleteTask(taskId).subscribe({
        next: () => {
          this.showToast('Задача успешно удалена');
          this.taskService.getTaskStats().subscribe();
        },
        error: (error) => {
          this.showToast(error?.error?.message || 'Ошибка удаления задачи', 'danger');
        }
      });
    }
  }

  /**
   * Поиск задач
   */
  searchTasks(query: string): void {
    this.taskService.searchQuery.set(query);
    this.taskService.currentPage.set(1);
    this.taskService.getTasks().subscribe();
  }

  /**
   * Очистить поиск
   */
  clearSearch(): void {
    this.taskService.searchQuery.set('');
    this.taskService.currentPage.set(1);
    this.taskService.getTasks().subscribe();
  }

  /**
   * Фильтровать по категории
   */
  filterByCategory(categoryIdStr: string): void {
    const categoryId = (categoryIdStr && categoryIdStr !== 'null' && categoryIdStr !== '') ? parseInt(categoryIdStr, 10) : null;
    this.taskService.selectedCategoryId.set(categoryId);
    this.taskService.currentPage.set(1);
    this.taskService.getTasks().subscribe();
  }

  /**
   * Изменить сортировку
   */
  changeSort(sortBy: string, sortOrder: 'asc' | 'desc'): void {
    this.taskService.sortBy.set(sortBy);
    this.taskService.sortOrder.set(sortOrder);
    this.taskService.currentPage.set(1);
    this.taskService.getTasks().subscribe();
  }

  /**
   * Переход на следующую страницу
   */
  nextPage(): void {
    if (this.hasNextPage()) {
      this.taskService.currentPage.set(this.currentPage() + 1);
      this.taskService.getTasks().subscribe();
    }
  }

  /**
   * Переход на предыдущую страницу
   */
  previousPage(): void {
    if (this.hasPreviousPage()) {
      this.taskService.currentPage.set(this.currentPage() - 1);
      this.taskService.getTasks().subscribe();
    }
  }

  /**
   * Установить размер страницы
   */
  setPageSize(size: string): void {
    const pageSize = parseInt(size, 10);
    if (pageSize > 0 && pageSize <= 100) {
      this.selectedPageSize.set(pageSize);
      this.taskService.pageSize.set(pageSize);
      this.taskService.currentPage.set(1);
      this.taskService.getTasks().subscribe();
    }
  }

  /**
   * Категории: создание
   */
  addCategory(): void {
    const name = this.newCategoryName().trim();
    if (!name) {
      this.showToast('Пожалуйста, введите название категории', 'danger');
      return;
    }
    if (name.length < 2) {
      this.showToast('Название категории должно быть не менее 2 символов', 'danger');
      return;
    }

    this.categoryService.createCategory({ name }).subscribe({
      next: (newCat) => {
        this.newCategoryName.set('');
        this.showToast(`Категория "${newCat.name}" успешно создана!`);
        this.categoryService.getCategories().subscribe();
      },
      error: (err) => {
        this.showToast(err?.error?.message || 'Ошибка создания категории', 'danger');
      }
    });
  }

  /**
   * Категории: начать редактирование
   */
  startEditCategory(cat: { id: number, name: string }): void {
    this.isEditingCategory.set({ [cat.id]: true });
    this.editCategoryName.set(cat.name);
  }

  /**
   * Категории: сохранить
   */
  saveCategory(id: number): void {
    const name = this.editCategoryName().trim();
    if (!name) {
      this.showToast('Название категории не может быть пустым', 'danger');
      return;
    }

    this.categoryService.updateCategory(id, { name }).subscribe({
      next: (updated) => {
        this.isEditingCategory.set({});
        this.showToast(`Категория обновлена на "${updated.name}"`);
        this.categoryService.getCategories().subscribe();
        this.taskService.getTasks().subscribe();
      },
      error: (err) => {
        this.showToast(err?.error?.message || 'Ошибка при обновлении категории', 'danger');
      }
    });
  }

  /**
   * Категории: отмена редактирования
   */
  cancelEditCategory(): void {
    this.isEditingCategory.set({});
    this.editCategoryName.set('');
  }

  /**
   * Категории: удаление
   */
  deleteCategory(id: number): void {
    if (confirm('Вы уверены, что хотите удалить эту категорию? Все связанные задачи останутся без категории.')) {
      this.categoryService.deleteCategory(id).subscribe({
        next: () => {
          this.showToast('Категория успешно удалена');
          this.categoryService.getCategories().subscribe();
          this.taskService.getTasks().subscribe();
        },
        error: (err) => {
          this.showToast(err?.error?.message || 'Ошибка удаления категории', 'danger');
        }
      });
    }
  }

  /**
   * Получить имя статуса задачи
   */
  getStatusName(isCompleted: boolean): string {
    return isCompleted ? 'Выполнено' : 'В ожидании';
  }

  /**
   * Получить CSS класс для статуса
   */
  getStatusClass(isCompleted: boolean): string {
    return isCompleted ? 'status-completed' : 'status-pending';
  }

  /**
   * Выход из приложения
   */
  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}

