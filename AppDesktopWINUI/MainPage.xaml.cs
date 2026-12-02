using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace AppDesktopWINUI
{
    /// <summary>
    /// The main content page displayed inside the application window.
    /// Add your UI logic, event handlers, and data binding here.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();

            // TODO: Add your initialization logic here.
        }


        private bool Mensaje = false;
        private void Saludar_Click(object sender, RoutedEventArgs e)
        {
            Mensaje = !Mensaje;

            if(Mensaje)
                TextBlock1.Text = "HOLA DESDE WINUI";
            else
            TextBlock1.Text = "HOLAA DESCLICKEE EL BOTON";
        }

        
    }
}
