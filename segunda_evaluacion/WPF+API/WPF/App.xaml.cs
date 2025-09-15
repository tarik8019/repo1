using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using MyApp.WPF.Services;
using System.Windows;
using WPF.Interfaces;
using WPF.Services;
using WPF.ViewModel;


namespace WPF
{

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

            // Registrar messenger ANTES de los ViewModels que lo inyecten:
            services.AddSingleton<IMessenger>(_ => WeakReferenceMessenger.Default);

            //view principal
            services.AddSingleton<MainWindow>();

            //view viewModels
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<LoginViewModel>();
            services.AddSingleton<RegisterViewModel>();
            services.AddSingleton<DashboardViewModel>();
            services.AddSingleton<ImportarExportarViewModel>();
            services.AddSingleton<PedidoViewModel>();
            services.AddSingleton<ProductoViewModel>();



            //Services
            services.AddSingleton<ITokenService, TokenService>();
            services.AddSingleton(typeof(IApiService<>), typeof(ApiService<>));
            services.AddSingleton(typeof(IArchivoService<>), typeof(ArchivoService<>));
            services.AddSingleton<IHttpJsonAuthProvider, HttpJsonAuthService>();
            services.AddSingleton(typeof(IHttpJsonEntityProvider<>), typeof(HttpJsonEntityService<>));


            return services.BuildServiceProvider();

        }
    }



}