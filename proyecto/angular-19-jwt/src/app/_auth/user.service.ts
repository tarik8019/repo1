import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class UserService {
  private readonly BASE_URL = 'http://localhost:5072/auth';

  constructor(private http: HttpClient) {}

  register(user: any): Observable<any> {
  return this.http.post(`${this.BASE_URL}/register`, user);
}

login(credentials: any): Observable<any> {
  return this.http.post(`${this.BASE_URL}/login`, credentials);
}

getUserById(id: string): Observable<any> {
  return this.http.get(`${this.BASE_URL}/${id}`);
}

deleteUser(id: string): Observable<any> {
  return this.http.delete(`${this.BASE_URL}/${id}`);
}

googleLogin(data: any): Observable<any> {
  return this.http.post(`${this.BASE_URL}/google-login`, data);
}

  getAdminBoard(): Observable<string> {
  return this.http.get(`${this.BASE_URL}/admin`, { responseType: 'text' });
}

}
