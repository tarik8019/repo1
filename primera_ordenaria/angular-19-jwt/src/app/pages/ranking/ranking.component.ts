import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../_services/ApiService';
import { forkJoin, map, catchError, of } from 'rxjs';

interface PartidaConUser {
  resultado: number;
  userName: string;
  [key: string]: any;  // para otras propiedades dinámicas
}

@Component({
  selector: 'app-ranking',
  imports: [CommonModule],
  templateUrl: './ranking.component.html',
  styleUrls: ['./ranking.component.css'],  
  standalone: true
})
export class RankingComponent implements OnInit {
  ranking: PartidaConUser[] = [];

  constructor(private apiService: ApiService) {}

  ngOnInit(): void {
    this.apiService.getPartidas().subscribe({
      next: data => {
        console.log('Partidas recibidas:', data);
        const partidasConResultado = data
          .filter(p => p.resultado && p.usuarioId)
          .map(p => ({ ...p, resultado: Number(p.resultado) }));

        const observables = partidasConResultado.map(p =>
          this.apiService.getUserById(p.usuarioId).pipe(
            map(user => ({
              ...p,
              userName: user?.nombre || 'Desconocido'
            })),
            catchError(() => of({
              ...p,
              userName: 'Desconocido'
            }))
          )
        );

        forkJoin(observables).subscribe({
          next: (partidasConUser: PartidaConUser[]) => {
            this.ranking = partidasConUser
              .sort((a, b) => b.resultado - a.resultado)
              .slice(0, 10);
          },
          error: err => console.error('Error en forkJoin:', err)
        });
      },
      error: err => console.error('Error al cargar partidas:', err)
    });
  }
}
