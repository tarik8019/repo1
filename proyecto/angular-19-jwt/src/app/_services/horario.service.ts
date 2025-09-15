import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { HorarioResponseDTO } from '../_models/horarioResponseDTO';


@Injectable({
  providedIn: 'root'
})
export class HorarioService {

    private apiUrl = 'http://localhost:5072/api/Horario';

  constructor(private http: HttpClient) {}

  getHorarios(): Observable<HorarioResponseDTO[]> {
    return this.http.get<HorarioResponseDTO[]>(this.apiUrl);
  }

  buscarHorarioIdPorDiaYHora(dia: string, hora: string): Observable<number> {
  return this.http.get<number>(`${this.apiUrl}/buscar-id?dia=${dia}&hora=${hora}`);
}

}
