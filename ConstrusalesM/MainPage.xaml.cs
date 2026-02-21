using ConstrusalesM.Pages;
using ConstrusalesM.Services;

namespace ConstrusalesM
{
    public partial class MainPage : ContentPage
    {
        InicioDeSesionService _service;

        //VendedorService _vendedorService;

        public MainPage()
        {
            InitializeComponent();
            _service = new InicioDeSesionService();
            //_vendedorService = new VendedorService();
            //_vendedorService = new VendedorService(Path.Combine(FileSystem.AppDataDirectory, "construsales.db3"));
            
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            string usuario;
            string contrasena;
            bool resultado;

            usuario = EntryUsuario.Text;
            contrasena = EntryContrasena.Text;
            resultado = _service.Iniciarsesion(usuario, contrasena);

            ActivityIndicatorControl.IsRunning = true;
            
            await Task.Delay(2000); // Simula un retraso de 2 segundos para el inicio de sesión

            if (resultado == true)
            {
                await DisplayAlert("Inicio de sesión", "¡Inicio de sesión exitoso!", "OK");
                ActivityIndicatorControl.IsRunning = false;
                // Navigation.PushAsync(new VendedorPage(_vendedorService));
                Navigation.PushAsync(new VendedorPage());
                
            }
            else
            {
                await DisplayAlert("Inicio de sesión", "Usuario o contraseña incorrectos.", "OK");
                ActivityIndicatorControl.IsRunning = false;
                
            }
        }
    }

}
