using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml;
using AppDesktopWINUI.Domain.Rules;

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


        
       
        private void Click_SayHi(object sender, RoutedEventArgs e)
        {
            Mensaje.Text = "HOLA DESDE WINUI";
        }
        private void Click_SayBye(object sender, RoutedEventArgs e)
        {
            Mensaje.Text = "ADIOS DESDE WINUI";
        }


        //ALTERNAR VARIABLE
        private bool MostrandoSaludo= false;
        private void Click_AlternarMensaje(object sender, RoutedEventArgs e)
        {
            MostrandoSaludo = !MostrandoSaludo;
            if(MostrandoSaludo)
            {
                Click_SayHi(sender, e);
            }
            else
            {
                Click_SayBye(sender, e);
            }
        }


        //evento click para el name

        Reglas r = new Reglas();

        private void Validar_Click(object sender ,RoutedEventArgs e)
        {
            var (esvalido, mensaje) = r.NombreValido(txtInput.Text) ;
            Mensaje.Text = mensaje;
            


        }

    }
}
