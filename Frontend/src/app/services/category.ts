import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Category } from '../model/recipe';
import { API_BASE_URL } from './api-config';

@Injectable({ providedIn: 'root' })
export class CategoryService {
  private readonly http = inject(HttpClient);
  private readonly url = `${API_BASE_URL}/categories`;

  getAll(): Observable<Category[]> {
    return this.http.get<Category[]>(this.url);
  }

  create(title: string): Observable<Category> {
    return this.http.post<Category>(this.url, { title });
  }

  update(id: number, title: string): Observable<void> {
    return this.http.put<void>(`${this.url}/${id}`, { title });
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
