import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { UserAccount, UserUpdate } from '../model/user';
import { API_BASE_URL } from './api-config';

@Injectable({ providedIn: 'root' })
export class UserService {
  private readonly http = inject(HttpClient);
  private readonly url = `${API_BASE_URL}/users`;

  getAll(): Observable<UserAccount[]> {
    return this.http.get<UserAccount[]>(this.url);
  }

  getById(id: number): Observable<UserAccount> {
    return this.http.get<UserAccount>(`${this.url}/${id}`);
  }

  update(id: number, request: UserUpdate): Observable<void> {
    return this.http.put<void>(`${this.url}/${id}`, request);
  }

  setBlocked(id: number, isBlocked: boolean): Observable<void> {
    return this.http.put<void>(`${this.url}/${id}/block`, { isBlocked });
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
