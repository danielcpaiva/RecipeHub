export interface UserAccount {
  id: number;
  name: string;
  email: string;
  username: string;
  role: string;
  isBlocked: boolean;
}

export interface UserUpdate {
  name: string;
  email: string;
  password?: string;
}
