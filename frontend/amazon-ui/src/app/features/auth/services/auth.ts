
import { Injectable } from '@angular/core';

export interface CurrentUser {
  userId: number;
  fullName: string;
  email: string;
  role: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private readonly TOKEN_KEY = 'authToken';
  private readonly USER_KEY = 'currentUser';

  // Store login information
  storeSession(token: string, user: CurrentUser): void {
    sessionStorage.setItem(this.TOKEN_KEY, token);
    sessionStorage.setItem(this.USER_KEY, JSON.stringify(user));
  }

  // Retrieve JWT
  getToken(): string | null {
    return sessionStorage.getItem(this.TOKEN_KEY);
  }

  // Retrieve logged-in user
  getCurrentUser(): CurrentUser | null {
    const user = sessionStorage.getItem(this.USER_KEY);

    if (!user) {
      return null;
    }

    try {
      return JSON.parse(user) as CurrentUser;
    } catch {
      return null;
    }
  }

  // Retrieve user role
  getRole(): string | null {
    return this.getCurrentUser()?.role ?? null;
  }

  // Check authentication
  isAuthenticated(): boolean {
    return !!this.getToken();
  }

  // Check Admin role
  isAdmin(): boolean {
    return this.getRole() === 'Admin';
  }

  // Check Customer role
  isCustomer(): boolean {
    return this.getRole() === 'Customer';
  }

  // Logout
  logout(): void {
    sessionStorage.removeItem(this.TOKEN_KEY);
    sessionStorage.removeItem(this.USER_KEY);
  }
}
