import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Comment, Favorite, Recipe, RecipeSearch, RecipeWrite } from '../model/recipe';
import { API_BASE_URL } from './api-config';

@Injectable({ providedIn: 'root' })
export class RecipeService {
  private readonly http = inject(HttpClient);
  private readonly url = `${API_BASE_URL}/recipes`;

  search(search: RecipeSearch = {}): Observable<Recipe[]> {
    let params = new HttpParams();

    if (search.title) {
      params = params.set('title', search.title);
    }
    if (search.categoryId) {
      params = params.set('categoryId', search.categoryId);
    }
    if (search.difficulty) {
      params = params.set('difficulty', search.difficulty);
    }
    if (search.maxDuration) {
      params = params.set('maxDuration', search.maxDuration);
    }
    if (search.ingredient) {
      params = params.set('ingredient', search.ingredient);
    }
    if (search.status) {
      params = params.set('status', search.status);
    }
    if (search.mine) {
      params = params.set('mine', true);
    }

    return this.http.get<Recipe[]>(this.url, { params });
  }

  getById(id: number): Observable<Recipe> {
    return this.http.get<Recipe>(`${this.url}/${id}`);
  }

  create(recipe: RecipeWrite): Observable<Recipe> {
    return this.http.post<Recipe>(this.url, recipe);
  }

  update(id: number, recipe: RecipeWrite): Observable<void> {
    return this.http.put<void>(`${this.url}/${id}`, recipe);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }

  submit(id: number): Observable<void> {
    return this.http.post<void>(`${this.url}/${id}/submit`, {});
  }

  approve(id: number): Observable<void> {
    return this.http.post<void>(`${this.url}/${id}/approve`, {});
  }

  reject(id: number, reason: string): Observable<void> {
    return this.http.post<void>(`${this.url}/${id}/reject`, { reason });
  }

  comments(id: number): Observable<Comment[]> {
    return this.http.get<Comment[]>(`${this.url}/${id}/comments`);
  }

  addComment(id: number, text: string): Observable<Comment> {
    return this.http.post<Comment>(`${this.url}/${id}/comments`, { text });
  }

  deleteComment(recipeId: number, commentId: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${recipeId}/comments/${commentId}`);
  }

  rate(id: number, value: number): Observable<Recipe> {
    return this.http.put<Recipe>(`${this.url}/${id}/rating`, { value });
  }

  addFavorite(id: number): Observable<Favorite> {
    return this.http.put<Favorite>(`${this.url}/${id}/favorite`, {});
  }

  removeFavorite(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}/favorite`);
  }
}
