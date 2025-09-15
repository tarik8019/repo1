namespace WPF.ViewModel
{
    public partial class MainViewModel : ViewModelBase
    {
        private ViewModelBase? _selectedViewModel;

        public MainViewModel(LoginViewModel loginViewModel, ReservaViewModel reservaViewModel, 
            DashboardViewModel dashboardViewModel, DiaNoLectivoViewModel diaNoLectivoViewModel,
            HorarioViewModel horarioViewModel
           )
        {
            
            LoginViewModel = loginViewModel;
            DashboardViewModel = dashboardViewModel;
            HorarioViewModel = horarioViewModel;
            ReservaViewModel = reservaViewModel;
            DiaNoLectivoViewModel = diaNoLectivoViewModel;    

            // Inicializamos la vista por defecto
            _selectedViewModel = dashboardViewModel;
        }

        public LoginViewModel LoginViewModel { get; }
        public DashboardViewModel DashboardViewModel { get; }
        public ReservaViewModel ReservaViewModel { get; }
        public HorarioViewModel HorarioViewModel { get; }
        public DiaNoLectivoViewModel DiaNoLectivoViewModel { get; }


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
