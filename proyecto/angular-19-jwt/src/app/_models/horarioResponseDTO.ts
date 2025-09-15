
import { ReservaResponseDTO } from './ReservaResponseDTO';

export interface HorarioResponseDTO {
  id: number;
  horaInicio: string; // TimeSpan en backend → string HH:mm:ss
  horaFin: string;
  diaSemana: string;
  descripcion?: string;
  reservas: ReservaResponseDTO[];
}