import { Component } from '@angular/core';
import { ExportImportService } from '../../_services/export-import.service';

@Component({
  selector: 'app-import-export',
  templateUrl: './import-export.component.html',
  styleUrls: ['./import-export.component.css']
})
export class ImportExportComponent {
  constructor(private exportImportService: ExportImportService) {}

  exportarUsuarios(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;

    const archivo = input.files[0];
    const lector = new FileReader();

    lector.onload = () => {
      try {
        const usuarios = JSON.parse(lector.result as string);
        this.exportImportService.importarUsuariosDesdeArchivo(usuarios).subscribe({
          next: () => alert('Usuarios importados correctamente.'),
          error: err => {
            console.error('Error al importar usuarios:', err);
            alert('Error al importar usuarios.');
          }
        });
      } catch (e) {
        alert('Archivo JSON inválido.');
      }
    };

    lector.readAsText(archivo);
  }

  
  importarUsuarios(): void {
    this.exportImportService.exportUsuarios().subscribe({
      next: (blob: Blob) => {
        const url = window.URL.createObjectURL(blob);
        const enlace = document.createElement('a');
        enlace.href = url;
        enlace.download = 'usuarios_exportados.json';
        document.body.appendChild(enlace);
        enlace.click();
        document.body.removeChild(enlace);
        window.URL.revokeObjectURL(url);
      },
      error: err => {
        console.error('Error al exportar usuarios:', err);
        alert('Error al exportar usuarios.');
      }
    });
  }
}
