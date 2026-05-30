import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { signal } from '@angular/core';
import { Observable } from 'rxjs';

export interface Category {
  id: number;
  name: string;
  userId: number;
}

export interface CreateCategoryDto {
  name: string;
}

@Injectable({
  providedIn: 'root'
})
export class CategoryService {
  private apiUrl = 'http://localhost:5062/api/categories';

  categories = signal<Category[]>([]);
  isLoadingCategories = signal(false);

  constructor(private http: HttpClient) {
    this.getCategories();
  }

  getCategories(): Observable<Category[]> {
    this.isLoadingCategories.set(true);
    return new Observable(observer => {
      this.http.get<Category[]>(this.apiUrl)
        .subscribe({
          next: (data) => {
            this.categories.set(data);
            observer.next(data);
            observer.complete();
          },
          error: (err) => {
            console.error('Error loading categories:', err);
            observer.error(err);
          },
          complete: () => this.isLoadingCategories.set(false)
        });
    });
  }

  createCategory(dto: CreateCategoryDto): Observable<Category> {
    return this.http.post<Category>(this.apiUrl, dto);
  }

  updateCategory(id: number, dto: CreateCategoryDto): Observable<Category> {
    return this.http.put<Category>(`${this.apiUrl}/${id}`, dto);
  }

  deleteCategory(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
