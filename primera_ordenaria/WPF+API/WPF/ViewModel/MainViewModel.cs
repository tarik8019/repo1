namespace WPF.ViewModel
{
    public partial class MainViewModel : ViewModelBase
    {
        private ViewModelBase? _selectedViewModel;

        public MainViewModel(LoginViewModel loginViewModel, RegisterViewModel registerViewModel,
            DashboardViewModel dashboardViewModel, ImportarExportarViewModel importarExportarViewModel,
            JuegoViewModel juegoViewModel)
        

        {
            
            LoginViewModel = loginViewModel;
            RegisterViewModel = registerViewModel;
            DashboardViewModel = dashboardViewModel;
            ImportarExportarViewModel = importarExportarViewModel;
            JuegoViewModel = juegoViewModel;
            // Inicializamos la vista por defecto
            _selectedViewModel = dashboardViewModel;
        }

        public LoginViewModel LoginViewModel { get; }
        public RegisterViewModel RegisterViewModel { get; }
        public DashboardViewModel DashboardViewModel { get; }
        public ImportarExportarViewModel ImportarExportarViewModel { get; }
        public JuegoViewModel JuegoViewModel { get; }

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
            if (SelectedViewModel is not null)
            {
                await SelectedViewModel.LoadAsync();
            }
        }


        
    }
}
