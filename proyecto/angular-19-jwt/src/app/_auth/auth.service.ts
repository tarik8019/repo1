import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';


const AUTH_API = 'http://localhost:5072/auth/';

const httpOptions = {
  headers: new HttpHeaders({ 'Content-Type': 'application/json' })
};

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  constructor(private http: HttpClient) {}

  googleLogin(idToken: string): Observable<any> {
  return this.http.post(
    AUTH_API + 'google-login',
    { idToken },
    httpOptions
  );
}
  logout(): void  {
    localStorage.removeItem('auth-token');
    localStorage.removeItem('auth-user');

  }

  getEmailFromToken(): string | null {
  const token = localStorage.getItem('auth-token');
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

}
