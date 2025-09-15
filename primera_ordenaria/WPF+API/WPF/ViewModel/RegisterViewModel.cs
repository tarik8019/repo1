using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using WPF.DTO.UserDto;
using WPF.Interfaces;




namespace WPF.ViewModel
{
    public partial class RegisterViewModel : ViewModelBase
    {
        [ObservableProperty]
        private string _nombre;

        [ObservableProperty]
        private string _email;

        [ObservableProperty]
        private string _password;

        [ObservableProperty]
        private string _role;

        public LoginViewModel LoginViewModel { get; }


        private readonly IHttpJsonAuthProvider _iHttpJsonAuthProvider;

        public RegisterViewModel(IHttpJsonAuthProvider iHttpJsonAuthProvider, LoginViewModel loginViewModel)
        {
            _iHttpJsonAuthProvider = iHttpJsonAuthProvider;
            LoginViewModel = loginViewModel;

        }

        [RelayCommand]
        public async Task Registro()
        {
            if (string.IsNullOrEmpty(Nombre) ||
                string.IsNullOrEmpty(Email) ||
                string.IsNullOrEmpty(Password) ||
                string.IsNullOrEmpty(Role))
            {
                MessageBox.Show("Por favor, rellene todos los campos.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            RegisterDTO userRegisterDTO = new()
            {
                Nombre = Nombre,
                Email = Email,
                Password = Password,
                Role = Role
            };

            try
            {
                bool success = await _iHttpJsonAuthProvider.RegisterAsync(userRegisterDTO);
                if (success)
                {
                    MessageBox.Show("Registro realizado con éxito.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Limpiar los campos
                    Nombre = string.Empty;
                    Email = string.Empty;
                    Password = string.Empty;
                    Role = string.Empty;

                    var mainWindow = App.Current.Services.GetService<MainViewModel>();
                    mainWindow.SelectedViewModel = mainWindow.LoginViewModel;
                }
                else
                {
                
                    MessageBox.Show("El registro ha fallado. Verifique los datos o intente con otro correo.",
                                    "Error de Registro",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error durante el registro: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        [RelayCommand]
        public void Login()
        {
            var mainWindow = App.Current.Services.GetService<MainViewModel>();
            if (mainWindow == null)
            {
                MessageBox.Show("Error al obtener la ventana Login.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            mainWindow.SelectedViewModel = mainWindow.LoginViewModel;

        }

        [RelayCommand]
        private void VolverDash()
        {
            var mainWindow = App.Current.Services.GetService<MainViewModel>();
            if (mainWindow == null)
            {
                MessageBox.Show("Error al obtener la ventana principal.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            mainWindow.SelectedViewModel = mainWindow.DashboardViewModel;
        }
    }
}