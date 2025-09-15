import { HorarioResponseDTO } from "./horarioResponseDTO";
import { EstadoReserva } from "./EstadoReserva";
export interface ReservaResponseDTO {
   id: number;
  profesorEmail: string;
   estado?: EstadoReserva;
  grupo: string;
  fecha: string;
  fechaSolicitud: string; 
  comentario?: string;
  aprobadoPorId?: string;
  horario: HorarioResponseDTO;
}

