import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../_services/ApiService';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { forkJoin, of } from 'rxjs';
import { map, catchError, tap } from 'rxjs/operators';

@Component({
  selector: 'app-partidas',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './partidas.component.html',
  styleUrls: ['./partidas.component.css']
})
export class PartidasComponent implements OnInit {
  partidas: any[] = [];
  partidasFiltradas: any[] = [];
  filtroUsuario = '';
  mostrarSoloActivas = false;

  constructor(private apiService: ApiService) {}

  ngOnInit(): void {
 this.apiService.getPartidas().subscribe(data => {
  const partidas = data
    .filter(p => p.usuarioId) // filtramos partidas sin usuarioId
    .sort((a, b) => new Date(b.fechaInicio).getTime() - new Date(a.fechaInicio).getTime());

  const observables = partidas.map(p =>
    this.apiService.getUserById(p.usuarioId!).pipe(
      map(u => ({ ...p, userName: u?.nombre || 'Desconocido' })),
      catchError(() => of({ ...p, userName: 'Desconocido' }))
    )
  );

  forkJoin(observables).subscribe(resultados => {
    this.partidas = resultados;
    this.filtrarPartidas();
  });
});

}

  filtrarPartidas(): void {
    const filtro = this.filtroUsuario.trim().toLowerCase();
    this.partidasFiltradas = this.partidas.filter(p =>
      (!this.mostrarSoloActivas || p.activa) &&
      (!filtro || p.userName?.toLowerCase().includes(filtro))
    );
  }

  alternarFiltro(): void {
    this.mostrarSoloActivas = !this.mostrarSoloActivas;
    this.filtrarPartidas();
  }

  trackById(index: number, partida: any): any {
    return partida.id;
  }
}
