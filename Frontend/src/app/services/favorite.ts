import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Favorite } from '../model/recipe';
import { API_BASE_URL } from './api-config';

@Injectable({ providedIn: 'root' })
export class FavoriteService {
  private readonly http = inject(HttpClient);

  mine(): Observable<Favorite[]> {
    return this.http.get<Favorite[]>(`${API_BASE_URL}/favorites`);
  }
}
