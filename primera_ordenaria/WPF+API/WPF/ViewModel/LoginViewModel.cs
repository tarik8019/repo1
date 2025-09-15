using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using WPF.DTO.UserDto;
using WPF.Interfaces;


namespace WPF.ViewModel
{
    public partial class LoginViewModel : ViewModelBase
    {
        private readonly IHttpJsonAuthProvider _iHttpJsonAuthProvider;




        [ObservableProperty]
        private string _email;

        [ObservableProperty]
        private string _passwordLogin;

        public LoginViewModel(IHttpJsonAuthProvider iHttpJsonAuthProvider)
        {
            _iHttpJsonAuthProvider = iHttpJsonAuthProvider;


        }

        [RelayCommand]
        public async Task Login()
        {

            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(PasswordLogin))
            {
                MessageBox.Show("Por favor, rellene ambos campos.", "Error de Inicio de Sesión", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var loginDto = new LoginDTO()
                {
                    Email = Email,
                    Password = PasswordLogin
                };

                var (success, errorMessage) = await _iHttpJsonAuthProvider.LoginAsync(loginDto);

                if (success)
                {
                    MessageBox.Show("Inicio de sesión exitoso.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

                  
                    var dashboard = App.Current.Services.GetService<DashboardViewModel>();
                    if (dashboard != null)
                        dashboard.IsLoggedIn = true;

                    var mainWindow = App.Current.Services.GetService<MainViewModel>();
                    await mainWindow.LoadAsync();

                    Email = string.Empty;
                    PasswordLogin = string.Empty;

                    mainWindow.SelectedViewModel = mainWindow.DashboardViewModel;
                }

                else
                {
                    MessageBox.Show(errorMessage, "Error de Inicio de Sesión", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show($"Ocurrió un error durante el inicio de sesión: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        [RelayCommand]
        private void Register()
        {

            var mainWindow = App.Current.Services.GetService<MainViewModel>();
            if (mainWindow != null)
            {
                mainWindow.SelectedViewModel = mainWindow.RegisterViewModel;
            }
            else
            {
                MessageBox.Show("Error al acceder a la ventana Register.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }




        }

        [RelayCommand]
        private void VolverDash()
        {
            var mainWindow = App.Current.Services.GetService<MainViewModel>();
            if (mainWindow == null)
            {
                MessageBox.Show("Error al acceder a la ventana principal.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            mainWindow.SelectedViewModel = mainWindow.DashboardViewModel;
        }
    }
}
