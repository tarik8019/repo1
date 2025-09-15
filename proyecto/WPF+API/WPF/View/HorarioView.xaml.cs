using System.Text.RegularExpressions;
using System.Windows.Controls;
using System.Windows.Input;

namespace WPF.View
{
    /// <summary>
    /// Lógica de interacción para HorarioView.xaml
    /// </summary>
    public partial class HorarioView : UserControl
    {
        public HorarioView()
        {
            InitializeComponent();
           
        }
        private void TimePicker_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (sender is Xceed.Wpf.Toolkit.TimePicker timePicker)
            {
                string currentText = timePicker.Text;

                // Comprobar si la longitud total ya es 5 (HH:mm)
                if (currentText.Length >= 5)
                {
                    e.Handled = true;
                    return;
                }

                // Solo permitir números y :
                if (!Regex.IsMatch(e.Text, @"[\d:]"))
                {
                    e.Handled = true;
                }
            }
        }
    }
}
