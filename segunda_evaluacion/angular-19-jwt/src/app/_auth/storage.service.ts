import { Injectable } from '@angular/core';

const USER_KEY = 'auth-user';
const TOKEN_KEY = 'auth-token';

@Injectable({
  providedIn: 'root',
})
export class StorageService {
  constructor() {}

  // Limpia todos los datos de sesión
  clean(): void {
    sessionStorage.clear();
  }

  // Guarda usuario
  saveUser(user: any): void {
    sessionStorage.setItem(USER_KEY, JSON.stringify(user));
  }

  // Recupera usuario
  getUser(): any | null {
    const user = sessionStorage.getItem(USER_KEY);
    return user ? JSON.parse(user) : null;
  }

  // Guarda token
  saveToken(token: string): void {
    sessionStorage.setItem(TOKEN_KEY, token);
  }

  // Recupera token
  getToken(): string | null {
    return sessionStorage.getItem(TOKEN_KEY);
  }

  // Verifica si el usuario ha iniciado sesión
  isLoggedIn(): boolean {
    return !!this.getToken();
  }
}
