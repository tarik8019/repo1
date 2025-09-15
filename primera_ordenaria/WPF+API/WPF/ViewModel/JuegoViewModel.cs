using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;
using WPF.Interfaces;
using WPF.Utils;
using WPF.DTO.EntityDto;
using Timer = System.Timers.Timer;

namespace WPF.ViewModel
{

    public partial class JuegoViewModel : ViewModelBase
    {

        private readonly Timer _amarilloTimer;

        private readonly Stopwatch _stopwatch = new();

        private readonly Random _random = new();

        private readonly IApiService<JuegoDTO> _apiService;
        private readonly ITokenService _tokenService;

        [ObservableProperty]
        private ObservableCollection<Circulo> circulos = new();

        [ObservableProperty]
        private bool mostrarResultado;

        [ObservableProperty]
        private int puntuacion;

        [ObservableProperty]
        private double tiempoTranscurrido;

        private int aciertos = 0;
        private int fallos = 0;
        private bool amarilloActivo = false;
        private double puntuacionMedia = 0;
        public JuegoViewModel(IApiService<JuegoDTO> apiService, ITokenService tokenService)
        {
            _apiService = apiService;
            _tokenService = tokenService;

            _amarilloTimer = new Timer(3000) { AutoReset = false };
            _amarilloTimer.Elapsed += (s, e) =>
            {
                amarilloActivo = false;
            };
        }

        [RelayCommand]
        private async Task IniciarPartidaAsync()
        {
            Circulos.Clear();
            aciertos = 0;
            fallos = 0;
            Puntuacion = 0;
            MostrarResultado = false;

            var token = await _tokenService.GetTokenAsync();
            var userId = JwtHelper.GetUserIdFromToken(token);

            var juegos = await _apiService.GetAllAsync(Constantes.JUEGO_URL);
            var juegosUsuario = juegos.Where(j => j.UsuarioId == userId).ToList();
            if (juegosUsuario.Any())
            {
                puntuacionMedia = juegosUsuario
                    .Select(j => j.Resultado)
                    .Average();
            }

            int total = 25;
            int verdes;
            int rojos;
            bool incluirEspeciales = puntuacionMedia > 100;

            if (incluirEspeciales)
            {
                // Reservamos 2 para amarillo y azul
                verdes = _random.Next(5, 15);
                rojos = total - verdes - 2;
                if (rojos < 0)
                {
                    rojos = 0;
                    verdes = total - 2;
                }
            }
            else
            {
                verdes = _random.Next(5, 15);
                rojos = total - verdes;
            }

            List<string> colores = new();
            colores.AddRange(Enumerable.Repeat("Green", verdes));
            colores.AddRange(Enumerable.Repeat("Red", rojos));

            if (incluirEspeciales)
            {
                colores.Add("Yellow");
                colores.Add("Blue");
            }

            colores = colores.OrderBy(c => _random.Next()).ToList();

            foreach (var color in colores)
            {
                Circulos.Add(new Circulo(color, OnCirculoClick));
            }

            _stopwatch.Restart();
        }


        private async void OnCirculoClick(Circulo c)
        {
            if (c.Clickeado) return; 

            c.Clickeado = true;

            switch (c.Color)
            {
                case "Green":
                    aciertos++;
                    break;
                case "Red":
                    fallos++;
                    break;
                case "Yellow":
                    amarilloActivo = true;
                    _amarilloTimer.Start();
                    break;
                case "Blue":
                    await Task.Delay(2000);
                    break;
            }
            if (Circulos.All(circ => circ.Clickeado || circ.Color != "Green"))
            {
                await FinalizarPartidaAsync();
            }
        }
        private async Task FinalizarPartidaAsync()
        {
            _stopwatch.Stop();
            TiempoTranscurrido = _stopwatch.Elapsed.TotalSeconds;
            Puntuacion = (int)((1000 / TiempoTranscurrido) + (aciertos * 10) - (fallos * 5));
            if (amarilloActivo) Puntuacion *= 2;

            MostrarResultado = true;
            var token = await _tokenService.GetTokenAsync();
            var userId = JwtHelper.GetUserIdFromToken(token);

            var juego = new JuegoDTO
            {
                Nombre = "Shooter de Reflejos",
                UsuarioId = userId,
                Resultado = Puntuacion,
                FechaInicio = DateTime.Now.AddSeconds(-TiempoTranscurrido),
                FechaFin = DateTime.Now
            };

            await _apiService.PostAsync(juego, Constantes.JUEGO_URL);
        }


        public partial class Circulo : ViewModelBase
        {
            public string Color { get; }

            public string Imagen => $"pack://application:,,,/Resources/{Color}_Circle.png";

            [ObservableProperty]
            private bool clickeado;

            public bool Visible => !Clickeado;

            partial void OnClickeadoChanged(bool value)
            {
                OnPropertyChanged(nameof(Visible));
            }

            public RelayCommand ClickCommand { get; }

            public Circulo(string color, Action<Circulo> onClick)
            {
                Color = color;
                ClickCommand = new RelayCommand(() => onClick(this));
            }
        }
    }
}
