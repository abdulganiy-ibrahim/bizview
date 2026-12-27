export interface User {
  id: string;
  email: string;
  username: string;
  phone?: string;
  lastSignIn?: Date;
  createdAt: Date;
}