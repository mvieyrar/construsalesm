using ConstrusalesM.Services;

namespace ConstrusalesM.Pages;

public partial class ContactoEditPage : ContentPage
{
	IContactoService _contactoService;
	public ContactoEditPage(IContactoService contactoService)
	{
		InitializeComponent();
		_contactoService = contactoService;
	}

	private async void ButtonGuardar_Clicked(object sender, EventArgs e)
	{
		var contacto = (Models.ContactoModel)BindingContext;
		if (EsValido())
		{
			ActivityIndicatorControl.IsRunning = true;
			await _contactoService.UpdateContactoAsync(contacto);
			await DisplayAlert("Actualizar Contacto", "Contacto actualizado exitosamente.", "OK");
			// Navegar de regreso a ContactoPage
			await Navigation.PushAsync(new ContactoPage());
			ActivityIndicatorControl.IsRunning = false;
		}
	}

	private bool EsValido()
	{
		// Aregar la lógica de validación
		// Nombre es obligatorio
		if (string.IsNullOrWhiteSpace(EntryNombre.Text))
		{
			DisplayAlert("Validación", "El nombre es obligatorio.", "OK");
			return false;
		}
		return true;
    }

}