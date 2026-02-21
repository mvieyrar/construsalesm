using ConstrusalesM.Services;

namespace ConstrusalesM.Pages;

public partial class ContactoPage : ContentPage
{
	IContactoService _contactoService;
	
    public ContactoPage()
	{
		InitializeComponent();
		_contactoService = new ContactoServiceWS();
		//_contactoService = new ContactoService(Path.Combine(FileSystem.AppDataDirectory, "construsales.db3"));
    }
	protected override async void OnAppearing()
	{
		base.OnAppearing();
		ActivityIndicatorControl.IsRunning = true;
		// Obtener la lista de contactos al aparecer la página
		var contactos = await _contactoService.GetContactosAsync();
		ContactoCollectionView.ItemsSource = contactos;
		ActivityIndicatorControl.IsRunning = false;
    }

    private void ButtonNuevo_Clicked(object sender, EventArgs e)
    {
		Navigation.PushAsync(new ContactoCreatePage(_contactoService));
    }

	private void ContactoCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		var selectedContacto = e.CurrentSelection.FirstOrDefault() as Models.ContactoModel;
		if (selectedContacto != null)
		{
			// Navegar a la página de detalles del contacto seleccionado
			Navigation.PushAsync(new ContactoDetailPage(_contactoService) { BindingContext = selectedContacto });
		}
    }
}