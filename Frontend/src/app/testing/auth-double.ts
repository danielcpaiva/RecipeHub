import { computed, signal, Signal } from '@angular/core';
import { AuthUser } from '../model/auth-data';

export interface AuthDouble {
  user: Signal<AuthUser | null>;
  isAdmin: Signal<boolean>;
  isAuthenticated: () => boolean;
  login: ReturnType<typeof vi.fn>;
  register: ReturnType<typeof vi.fn>;
  logout: ReturnType<typeof vi.fn>;
  updateFullName: ReturnType<typeof vi.fn>;
  getToken: ReturnType<typeof vi.fn>;
}

export function createAuthDouble(initial: AuthUser | null = null): AuthDouble {
  const current = signal<AuthUser | null>(initial);
  return {
    user: current,
    isAdmin: computed(() => current()?.role === 'Admin'),
    isAuthenticated: () => current() !== null,
    login: vi.fn(),
    register: vi.fn(),
    logout: vi.fn(),
    updateFullName: vi.fn(),
    getToken: vi.fn(),
  };
}

export const guest = null;

export const member: AuthUser = {
  id: 2,
  fullName: 'Ana Silva',
  username: 'ana',
  role: 'User',
};

export const administrator: AuthUser = {
  id: 1,
  fullName: 'Admin User',
  username: 'admin',
  role: 'Admin',
};
