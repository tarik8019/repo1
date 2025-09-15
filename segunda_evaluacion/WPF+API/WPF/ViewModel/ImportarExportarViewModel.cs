using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using WPF.DTO.UserDto;
using WPF.Interfaces;
using WPF.Utils;

namespace WPF.ViewModel
{
    public partial class ImportarExportarViewModel : ViewModelBase
    {
        private readonly IArchivoService<UserDTO> _archivoService;

        [ObservableProperty]
        private ObservableCollection<UserDTO> usuarios = new();

        [ObservableProperty]
        private string mensaje;

        [ObservableProperty]
        private bool isMensajeVisible;

        public ImportarExportarViewModel(IArchivoService<UserDTO> archivoService)
        {
            _archivoService = archivoService;
        }

        [RelayCommand]
        public async Task ImportarDesdeArchivoAsync()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = Constantes.JSON_FILTER,
                Title = "Seleccionar archivo JSON para importar"
            };

            if (openFileDialog.ShowDialog() != true)
                return;

            if (!File.Exists(openFileDialog.FileName))
            {
                MostrarMensaje("El archivo seleccionado no existe.");
                return;
            }

            var success = await _archivoService.ImportarDesdeArchivoAsync(Constantes.IMPORT_URL, openFileDialog.FileName);

            if (!success)
            {
                MostrarMensaje("Error al importar datos desde el archivo.");
                return;
            }

            var datos = await _archivoService.LeerDesdeFicheroAsync(openFileDialog.FileName);

            Usuarios.Clear();
            foreach (var user in datos)
                Usuarios.Add(user);

            MostrarMensaje("Datos importados correctamente a la base de datos.");
        }

        [RelayCommand]
        public async Task ExportarDesdeApiAsync()
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = Constantes.JSON_FILTER,
                FileName = "usuarios_exportados.json",
                Title = "Guardar archivo JSON exportado"
            };

            if (saveFileDialog.ShowDialog() != true)
                return;

            var success = await _archivoService.ExportarDesdeApiAsync(Constantes.EXPORT_URL, saveFileDialog.FileName);

            if (!success)
            {
                MostrarMensaje("Error al exportar datos desde la API.");
                return;
            }

            var datos = await _archivoService.LeerDesdeFicheroAsync(saveFileDialog.FileName);

            Usuarios.Clear();
            foreach (var user in datos)
                Usuarios.Add(user);

            MostrarMensaje($"Datos exportados correctamente y guardados en:\n{saveFileDialog.FileName}");
        }

        [RelayCommand]
        public void VolverDash()
        {
            var mainWindow = App.Current.Services.GetService<MainViewModel>();
            if (mainWindow == null)
            {
                MessageBox.Show("Error al acceder a la ventana principal.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            mainWindow.SelectedViewModel = mainWindow.DashboardViewModel;
        }

        private void MostrarMensaje(string texto)
        {
            Mensaje = texto;
            IsMensajeVisible = true;
        }
    }
}