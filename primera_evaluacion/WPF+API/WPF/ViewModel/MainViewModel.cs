using System.Windows;

namespace WPF.ViewModel
{
    public partial class MainViewModel : ViewModelBase
    {
        private ViewModelBase? _selectedViewModel;

        public MainViewModel(PlanetViewViewModel planetViewViewModel, AddPlanetViewModel addPlanetViewModel,
            DashboardViewModel dashboardViewModel,
            GalaxyOverViewModel galaxyOverViewModel, GalaxyGridViewViewModel galaxyGridViewViewModel
            )

        {      
        
            DashboardViewModel = dashboardViewModel;
            GalaxyOverViewModel = galaxyOverViewModel;
            GalaxyGridViewViewModel = galaxyGridViewViewModel;
            AddPlanetViewModel = addPlanetViewModel;
            PlanetViewViewModel = planetViewViewModel;


            // Inicializamos la vista por defecto
            _selectedViewModel = dashboardViewModel;
        }

   
        public DashboardViewModel DashboardViewModel { get; }
        public GalaxyGridViewViewModel GalaxyGridViewViewModel { get; }
        public GalaxyOverViewModel GalaxyOverViewModel { get; }
        public AddPlanetViewModel AddPlanetViewModel { get; }
        public PlanetViewViewModel PlanetViewViewModel { get; }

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
