using ConstrusalesM.Models;
using ConstrusalesM.Services;

namespace ConstrusalesM.Pages;

public partial class ContactoDetailPage : ContentPage
{
	private IContactoService _contactoService;
    public ContactoDetailPage(IContactoService contactoService)
	{
		InitializeComponent();
		_contactoService = contactoService;

    }
	protected override void OnAppearing()
	{
		base.OnAppearing();
		// Cargar los detalles del contacto utilizando _contactoService
		ContactoModel contacto = null;
		contacto = (ContactoModel)BindingContext;
	}
	private void ButtonEditar_Clicked(object sender, EventArgs e)
	{
		var selectedContacto = (ContactoModel)BindingContext;
		if (selectedContacto != null)
		{
			// Navegar a la página de detalles del vendedor seleccionado
			Navigation.PushAsync(new ContactoEditPage(_contactoService) { BindingContext = selectedContacto });
        }
    }

    private async void ButtonEliminar_Clicked(object sender, EventArgs e)
    {
		bool confirmacion = await DisplayAlert("Eliminar Contacto", "¿Estás seguro de que deseas eliminar este contacto?", "Sí", "No");
        // Lógica para eliminar el contacto utilizando _contactoService
		if (confirmacion)
		{
			await _contactoService.DeleteContactoAsync(((ContactoModel)BindingContext).con_id);
			await Navigation.PopAsync();
        }
    }
}