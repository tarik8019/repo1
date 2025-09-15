import {Component,OnInit,OnDestroy,ChangeDetectorRef} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { Subscription, interval } from 'rxjs';

import { StorageService } from '../../../_auth/storage.service';
import { HorarioService } from '../../../_services/horario.service';
import { ReservaService } from '../../../_services/reserva.service';

import { HorarioResponseDTO } from '../../../_models/horarioResponseDTO';
import { ReservaResponseDTO } from '../../../_models/ReservaResponseDTO';
import { EstadoReserva } from '../../../_models/EstadoReserva';
import { CreateReservaDTO } from '../../../_models/CreateReservaDTO';
import { DiaNoLectivoResponseDTO } from '../../../_models/DiaNoLectivoResponseDTO';
import { DiaNoLectivoService } from '../../../_services/diaNoLectivo.service';
@Component({
  selector: 'app-horario',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css'],
})
export class HomeComponent implements OnInit, OnDestroy {
  EstadoReserva = EstadoReserva;

  diasSemana: { nombre: string; fecha: Date }[] = [];
  fechaSeleccionada = this.formatoFechaInput(new Date());
  horas: string[] = [];
  slotDescriptions: Record<string, string> = {};

  diasDelMes: string[] = []; // ejemplo: ['2025-06-01', '2025-06-02', ...]
  diasNoLectivos: DiaNoLectivoResponseDTO[] = [];

  horarios: HorarioResponseDTO[] = [];
  reservas: ReservaResponseDTO[] = [];
  errorMessage = '';
  comentarioReserva = '';
  emailProfesor = '';

  mostrarSelectorGrupo = false;
  diaSeleccionado = '';
  horaSeleccionada = '';
  grupoSeleccionado: string | null = null;

  private refreshReservasSub?: Subscription;

  constructor(
    private horarioSvc: HorarioService,
    private reservaSvc: ReservaService,
    private diaNoLectivoService: DiaNoLectivoService,
    private storageService: StorageService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    const user = this.storageService.getUser();
    this.emailProfesor = user?.email ?? '';

  this.refrescarDatos();

    this.refreshReservasSub = interval(10000).subscribe(() =>
      this.cargarReservas()
    );
     this.generarDiasDelMes(2025, 5); 
    this.diaNoLectivoService.getDiaNoLectivo().subscribe({
  next: (data) => {
    this.diasNoLectivos = data.map(d => ({
      ...d,
      fecha: d.fecha.split('T')[0]
    }));
    console.log('Días no lectivos:', this.diasNoLectivos);
  },
  error: (err) => console.error('Error al cargar los días no lectivos', err)
});

  }
  refrescarDatos(): void {
  this.actualizarSemana();
  this.cargarHorarios();
  this.cargarReservas();
  
}

  onFechaChange() {
   this.refrescarDatos();
}


  ngOnDestroy(): void {
    this.refreshReservasSub?.unsubscribe();
  }

    generarDiasDelMes(año: number, mes: number): void {
  this.diasDelMes = []; // ← limpiar primero
  const totalDias = new Date(año, mes + 1, 0).getDate();
  for (let dia = 1; dia <= totalDias; dia++) {
    const fecha = new Date(año, mes, dia).toISOString().split('T')[0];
    this.diasDelMes.push(fecha);
  }
}


  obtenerMotivo(fecha: string): string | null {
    const dia = this.diasNoLectivos.find(d => d.fecha === fecha);
    return dia?.motivo ?? null;
  }

esDiaNoLectivo(fecha: Date): boolean {
  const fechaStr = this.formatoFechaInput(fecha);
  return this.diasNoLectivos.some(d => d.fecha === fechaStr);
}

  private cargarHorarios(): void {
    this.horarioSvc.getHorarios().subscribe({
      next: (datos) => {
        this.horarios = datos;
        this.reservas = datos.flatMap((h) => h.reservas ?? []);

        const horasSet = new Set<string>();
        datos.forEach((h) => {
          const horaKey = this.formatearHora(h);
          horasSet.add(horaKey);
          if (h.descripcion?.trim()) {
            this.slotDescriptions[horaKey] = h.descripcion.trim();
          }
        });

        this.horas = Array.from(horasSet).sort();
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.errorMessage = `Error ${err.status}: ${err.statusText || 'desconocido'}`;
      },
    });
  }

  private cargarReservas(): void {
    this.reservaSvc.getReservas().subscribe({
      next: (reservas) => {
        this.reservas = reservas;
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.errorMessage = `Error al cargar reservas: ${err.message}`;
      },
    });
  }

  obtenerReservaPorFecha(fecha: Date, hora: string): ReservaResponseDTO | undefined {
    if (!hora.trim()) return undefined;
    return this.reservas.find(
      (r) =>
        this.mismasFechas(fecha, new Date(r.fecha)) &&
        r.horario.horaInicio === hora
    );
  }

  getContenidoCelda(reserva?: ReservaResponseDTO): string {
    if (!reserva) return 'Disponible';

    const fechaReserva = new Date(reserva.fecha);
    const hoy = new Date();
    hoy.setHours(0, 0, 0, 0);

    if (fechaReserva < hoy) {
      this.reservas = this.reservas.filter((r) => r !== reserva);
      return 'Disponible';
    }

    switch (reserva.estado) {
      case EstadoReserva.Pendiente:
        return `Pendiente: ${reserva.grupo} (${reserva.profesorEmail})`;
      case EstadoReserva.Aprobada:
        return `Reservada: ${reserva.grupo} (${reserva.profesorEmail})`;
      default:
        return 'Disponible';
    }
  }

  seleccionarCeldaPorFecha(fecha: Date, hora: string): void {
  if (!hora.trim() || this.esRecreo(hora)) return;

  const reservaExistente = this.obtenerReservaPorFecha(fecha, hora);
  if (reservaExistente) {
    alert(reservaExistente.estado === EstadoReserva.Pendiente ? 'Reserva pendiente.' : 'Ya reservado.');
    return;
  }

  this.fechaSeleccionada = this.formatoFechaInput(fecha); // <-- Cambiar a fecha clicada
  this.horaSeleccionada = hora;
  this.mostrarSelectorGrupo = true;
}


confirmarReserva(): void {
  if (!this.grupoSeleccionado) {
    alert('Debe seleccionar un grupo.');
    return;
  }

const nuevaReserva: CreateReservaDTO = {
  fecha: new Date(this.fechaSeleccionada),
  grupo: this.grupoSeleccionado,
  profesorEmail: this.emailProfesor,
  comentario: this.comentarioReserva.trim(),
  fechaSolicitud: new Date().toISOString(),
  horarioId: this.obtenerHorarioId(this.horaSeleccionada),
};


  this.reservaSvc.crearReserva(nuevaReserva).subscribe({
    next: () => {
      this.cargarReservas();
      this.cerrarSelectorGrupo();
    },
    error: (err) => {
      this.errorMessage = `Error al crear reserva: ${err.message}`;
    },
  });
}


  cerrarSelectorGrupo(): void {
    this.mostrarSelectorGrupo = false;
    this.grupoSeleccionado = null;
    this.comentarioReserva = '';
  }

  formatoFechaInput(date: Date): string {
    return date.toISOString().split('T')[0];
  }

 actualizarSemana(): void {
  const fecha = new Date(this.fechaSeleccionada);
  const diaSemana = fecha.getDay(); // 0 (domingo) - 6 (sábado)
  const lunes = new Date(fecha); // Copia
  lunes.setDate(fecha.getDate() - (diaSemana === 0 ? 6 : diaSemana - 1)); // lunes anterior

  this.diasSemana = [];
  for (let i = 0; i < 5; i++) { // De lunes a viernes
    const dia = new Date(lunes);
    dia.setDate(lunes.getDate() + i);
    this.diasSemana.push({
      nombre: this.obtenerNombreDia(dia),
      fecha: dia
    });
  }
}

obtenerNombreDia(fecha: Date): string {
  return fecha.toLocaleDateString('es-ES', { weekday: 'long' });
}


  obtenerHorarioId(hora: string): number {
  const horario = this.horarios.find(h => h.horaInicio === hora);
  if (!horario) {
    throw new Error(`No se encontró un horario con la hora: ${hora}`);
  }
  return horario.id;
}

  formatearHora(horario: HorarioResponseDTO): string {
    return horario.horaInicio ?? '';
  }

  obtenerDescripcionFranja(hora: string): string {
    return this.slotDescriptions[hora] || hora;
  }

getFranjaHoraria(hora: string): string {
  const horario = this.horarios.find(h => h.horaInicio === hora);
  if (!horario) return hora;

  const inicio = horario.horaInicio.substring(0, 5); // Ej: "08:30"
  const fin = horario.horaFin ? horario.horaFin.substring(0, 5) : '';

  return `${inicio} → ${fin}`;
}


  esRecreo(hora: string): boolean {
    return this.obtenerDescripcionFranja(hora).toLowerCase().includes('recreo');
  }

  esJornadaPartida(hora: string): boolean {
    return this.obtenerDescripcionFranja(hora).toLowerCase().includes('jornada partida');
  }

  mismasFechas(a: Date, b: Date): boolean {
    return (
      a.getFullYear() === b.getFullYear() &&
      a.getMonth() === b.getMonth() &&
      a.getDate() === b.getDate()
    );
  }
}
