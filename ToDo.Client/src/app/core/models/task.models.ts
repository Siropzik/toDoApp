/**
 * Интерфейс категории задачи
 */
export interface TaskCategory {
  id: number;
  name: string;
  description?: string;
}

/**
 * Интерфейс задачи (ToDoTask)
 */
export interface ToDoTask {
  id: number;
  title: string;
  description?: string;
  categoryId?: number | null;
  categoryName?: string;
  isCompleted: boolean;
  dueDate?: Date | string;
  createdAt: Date | string;
  updatedAt?: Date | string;
}

/**
 * Приоритеты задачи
 */
export enum TaskPriority {
  Low = 'Low',
  Medium = 'Medium',
  High = 'High',
  Urgent = 'Urgent'
}

/**
 * Запрос для создания задачи
 */
export interface CreateTaskRequest {
  title: string;
  description?: string;
  categoryId?: number | null;
  dueDate?: Date | string;
}

/**
 * Запрос для обновления задачи
 */
export interface UpdateTaskRequest {
  title?: string;
  description?: string;
  categoryId?: number | null;
  dueDate?: Date | string;
  isCompleted?: boolean;
}

/**
 * Запрос для переключения статуса задачи
 */
export interface ToggleTaskStatusRequest {
  isCompleted: boolean;
}

/**
 * Запрос для получения список задач
 */
export interface GetTasksRequest {
  pageNumber?: number;
  pageSize?: number;
  searchQuery?: string;
  categoryId?: number | null;
  sortBy?: 'createdAt' | 'dueDate' | 'title';
  sortOrder?: 'asc' | 'desc';
}

/**
 * Результат пагинации
 */
export interface PaginatedResult<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalItems: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

/**
 * Интерфейс статистики задач
 */
export interface TaskStats {
  totalCount: number;
  completedCount: number;
  pendingCount: number;
}

