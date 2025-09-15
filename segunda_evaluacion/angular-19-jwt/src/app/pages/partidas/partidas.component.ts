import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../_services/ApiService';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-partidas',
  imports: [CommonModule,FormsModule], 
  templateUrl: './partidas.component.html',
  styleUrl: './partidas.component.css',
   standalone:true
})
export class PartidasComponent implements OnInit {
  partidas: any[] = [];
  partidasFiltradas: any[] = [];
  filtroUsuario = '';
  mostrarSoloActivas = false;

  constructor(private apiService: ApiService) {}

  ngOnInit(): void {
    this.apiService.getPartidas().subscribe(data => {
      this.partidas = data.sort((a, b) => new Date(b.fechaInicio).getTime() - new Date(a.fechaInicio).getTime());
      this.filtrarPartidas();
    });
  }

  filtrarPartidas(): void {
    this.partidasFiltradas = this.partidas.filter(p =>
      (!this.mostrarSoloActivas || p.activa) &&
      (!this.filtroUsuario || p.userName.toLowerCase().includes(this.filtroUsuario.toLowerCase()))
    );
  }

  alternarFiltro(): void {
    this.mostrarSoloActivas = !this.mostrarSoloActivas;
    this.filtrarPartidas();
  }
}
