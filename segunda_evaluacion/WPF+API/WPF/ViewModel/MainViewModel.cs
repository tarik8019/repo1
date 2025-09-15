using System.Windows;

namespace WPF.ViewModel
{
    public partial class MainViewModel : ViewModelBase
    {
        private ViewModelBase? _selectedViewModel;

        public MainViewModel(LoginViewModel loginViewModel, RegisterViewModel registerViewModel,
            DashboardViewModel dashboardViewModel, ImportarExportarViewModel importarExportarViewModel,
            ProductoViewModel productoViewModel, PedidoViewModel pedidoViewModel)

        {      
            LoginViewModel = loginViewModel;
            RegisterViewModel = registerViewModel;
            DashboardViewModel = dashboardViewModel;
            ImportarExportarViewModel = importarExportarViewModel;
            PedidoViewModel = pedidoViewModel;
            ProductoViewModel = productoViewModel;
            // Inicializamos la vista por defecto
            _selectedViewModel = dashboardViewModel;
        }

        public LoginViewModel LoginViewModel { get; }
        public RegisterViewModel RegisterViewModel { get; }
        public DashboardViewModel DashboardViewModel { get; }
        public ImportarExportarViewModel ImportarExportarViewModel { get; }
        public ProductoViewModel ProductoViewModel { get; }
        public PedidoViewModel PedidoViewModel { get; }

        public ViewModelBase? SelectedViewModel
        {
            get => _selectedViewModel;
            set
            {
                SetProperty(ref _selectedViewModel, value);
            }
        }

        public async override Task LoadAsync()
        {
            MessageBox.Show("LoadAsync del MainViewModel ejecutado");
            if (SelectedViewModel is not null)
            {

                await SelectedViewModel.LoadAsync();
            }
        }


        
    }
}
