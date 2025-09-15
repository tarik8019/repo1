import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreateReservaDTO } from '../_models/CreateReservaDTO';
import { ReservaResponseDTO } from '../_models/ReservaResponseDTO';  // Importa el DTO de respuesta

@Injectable({
  providedIn: 'root'
})
export class ReservaService {
  private apiUrl = 'http://localhost:5072/api/Reservas'; 

  constructor(private http: HttpClient) { }

  crearReserva(reserva: CreateReservaDTO): Observable<ReservaResponseDTO> {
    return this.http.post<ReservaResponseDTO>(this.apiUrl, reserva);
  }

  getReservas(): Observable<ReservaResponseDTO[]> {
    return this.http.get<ReservaResponseDTO[]>(this.apiUrl);
  }
}
