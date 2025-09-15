using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using WPF.ViewModel;
using WPF.Interfaces;
using WPF.Services;
using MyApp.WPF.Services;
using WPF.Service;


namespace WPF
{

    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>


    public partial class App : Application
    {
        public App()
        {
            Services = ConfigureServices();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var mainWindow = Current.Services.GetService<MainWindow>();
            mainWindow?.Show();
        }
        public new static App Current => (App)Application.Current;
        public IServiceProvider Services { get; }

        private static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            services.AddLogging();

            //Esto registra HttpClient
            services.AddHttpClient(); 

            //view principal
            services.AddSingleton<MainWindow>();

            //view viewModels
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<LoginViewModel>();
            services.AddSingleton<DashboardViewModel>();
            services.AddSingleton<ReservaViewModel>();
            services.AddSingleton<HorarioViewModel>();
            services.AddSingleton<DiaNoLectivoViewModel>();


            //Services        
            services.AddSingleton<IEmailProvider, EmailService>();
            services.AddSingleton<ITokenService, TokenService>();
            services.AddSingleton(typeof(IApiService<>), typeof(ApiService<>));
            services.AddSingleton<IHttpJsonAuthProvider, HttpJsonAuthService>();
            services.AddSingleton(typeof(IHttpJsonEntityProvider<>), typeof(HttpJsonEntityService<>));
            return services.BuildServiceProvider();
           
        }
    }



}