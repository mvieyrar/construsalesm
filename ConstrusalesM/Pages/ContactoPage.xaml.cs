using ConstrusalesM.Services;

namespace ConstrusalesM.Pages;

public partial class ContactoPage : ContentPage
{
	ContactoService _contactoService;
    public ContactoPage(ContactoService contactoService)
	{
		InitializeComponent();
		//_contactoService = new ContactoService();
		_contactoService = contactoService;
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


}