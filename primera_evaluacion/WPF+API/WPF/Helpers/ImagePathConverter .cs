using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace WPF.Helpers
{
    public class ImagePathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string GetImageUri(string fileName)
                => $"pack://application:,,,/Resources/{fileName}";

            if (value is string fileName && !string.IsNullOrWhiteSpace(fileName))
            {
                try
                {
                    var uri = new Uri(GetImageUri(fileName), UriKind.Absolute);
                    return new BitmapImage(uri);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error cargando imagen '{fileName}': {ex.Message}");
                    // Si la imagen no existe, intenta cargar la imagen por defecto
                }
            }

            try
            {
                var fallbackUri = new Uri(GetImageUri("Not_found.png"), UriKind.Absolute);
                return new BitmapImage(fallbackUri);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error cargando imagen por defecto: {ex.Message}");
                return null; // O un BitmapImage vacío si prefieres
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
