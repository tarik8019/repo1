import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ExportImportService {
  private baseUrl = 'http://localhost:5072/auth/User'; 

  constructor(private http: HttpClient) {}

exportUsuarios(): Observable<Blob> {
  return this.http.get(`${this.baseUrl}/export`, {
    responseType: 'blob'
  });
}

  // Importar usuarios con GET (sin cuerpo, recibe JSON con usuarios)
  importarUsuariosDesdeArchivo(usuarios: any[]): Observable<any> {
  return this.http.post(`${this.baseUrl}/import`, usuarios, {
    headers: new HttpHeaders({
      'Content-Type': 'application/json'
    })
  });
}
}

