import { EstadoReserva } from "./EstadoReserva";
export interface CreateReservaDTO {
  profesorEmail: string;
  grupo: string;
  fecha:Date;
  fechaSolicitud: string; // formato ISO
  horarioId: number;
  comentario?: string;
  estado?: EstadoReserva;
}
