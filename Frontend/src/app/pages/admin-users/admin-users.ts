import { Component, inject, OnInit, signal } from '@angular/core';
import { UserAccount } from '../../model/user';
import { readApiError } from '../../services/api-error';
import { AuthService } from '../../services/auth';
import { UserService } from '../../services/user';

@Component({
  selector: 'app-admin-users',
  templateUrl: './admin-users.html',
})
export class AdminUsers implements OnInit {
  private readonly usersApi = inject(UserService);
  private readonly auth = inject(AuthService);

  readonly users = signal<UserAccount[]>([]);
  readonly errorMessage = signal('');

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.usersApi.getAll().subscribe({
      next: (users) => {
        this.users.set(users);
        this.errorMessage.set('');
      },
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not load users.')),
    });
  }

  isSelf(id: number): boolean {
    return this.auth.user()?.id === id;
  }

  toggleBlock(user: UserAccount): void {
    this.usersApi.setBlocked(user.id, !user.isBlocked).subscribe({
      next: () => this.load(),
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not update the user.')),
    });
  }

  remove(user: UserAccount): void {
    if (!window.confirm(`Delete ${user.name}? Their recipes and account will be removed.`)) {
      return;
    }

    this.usersApi.delete(user.id).subscribe({
      next: () => this.load(),
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not delete the user.')),
    });
  }
}
