import { DiaNoLectivoResponseDTO } from '../_models/DiaNoLectivoResponseDTO';
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class DiaNoLectivoService {

    private apiUrl = 'http://localhost:5072/api/DiaNoLectivo';

  constructor(private http: HttpClient) {}

  getDiaNoLectivo(): Observable<DiaNoLectivoResponseDTO[]> {
    return this.http.get<DiaNoLectivoResponseDTO[]>(this.apiUrl);
  }



}
