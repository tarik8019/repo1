// src/app/_services/auth.service.ts
import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';

const AUTH_API = 'http://localhost:7777/auth/User/';
const httpOptions = {
  headers: new HttpHeaders({ 'Content-Type': 'application/json' })
};

@Injectable({ providedIn: 'root' })
export class AuthService {
  constructor(private http: HttpClient) {}

  // Login clásico con email y contraseña
  login(email: string, password: string): Observable<any> {
    return this.http.post(AUTH_API + 'login', { email, password }, httpOptions);
  }

  // Login con Google (token de Google)
  googleLogin(idToken: string): Observable<any> {
    return this.http.post(AUTH_API + 'google-login', { idToken }, httpOptions);
  }

  // Registro de usuario
  register(nombre: string, email: string, password: string, role: string = 'Angular_User'): Observable<any> {
    return this.http.post(AUTH_API + 'register', { nombre, email, password, role }, httpOptions);
  }

  // Cierre de sesión
  logout(): void {
    sessionStorage.removeItem('auth-token');
    sessionStorage.removeItem('auth-user');
  }

  // Obtener email desde el token JWT
  getEmailFromToken(): string | null {
    const token = sessionStorage.getItem('auth-token');
    if (!token) return null;

    try {
      const payloadBase64 = token.split('.')[1];
      const payloadJson = atob(payloadBase64);
      const payload = JSON.parse(payloadJson);
      return payload.email || null;
    } catch (error) {
      console.error('Error decoding token:', error);
      return null;
    }
  }

  // Guardar token y usuario tras login/registro
  saveAuthData(token: string, user: any): void {
    sessionStorage.setItem('auth-token', token);
    sessionStorage.setItem('auth-user', JSON.stringify(user));
  }

  getToken(): string | null {
    return sessionStorage.getItem('auth-token');
  }

  getCurrentUser(): any | null {
    const user = sessionStorage.getItem('auth-user');
    return user ? JSON.parse(user) : null;
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }
}
