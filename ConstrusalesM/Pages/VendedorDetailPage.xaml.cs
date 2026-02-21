using ConstrusalesM.Models;
using ConstrusalesM.Services;
using Microsoft.Extensions.Logging;

namespace ConstrusalesM.Pages;

public partial class VendedorDetailPage : ContentPage
{
	private IVendedorService _vendedorService;
	public VendedorDetailPage(IVendedorService vendedorService)
	{
		InitializeComponent();
		_vendedorService = vendedorService;
    }

	protected override void OnAppearing()
	{
		base.OnAppearing();
        // Cargar los detalles del vendedor utilizando _vendedorService
        VendedorModel vendedor = null;
        vendedor = (VendedorModel)BindingContext;
    }

    private async void ButtonEliminar_Clicked(object sender, EventArgs e)
    {
		bool confirmacion = await DisplayAlert("Eliminar Vendedor", "¿Estás seguro de que deseas eliminar este vendedor?", "Sí", "No");
		// Lógica para eliminar el vendedor utilizando _vendedorService
		if (confirmacion)
		{
			await _vendedorService.DeleteVendedorAsync(((VendedorModel)BindingContext).ven_id);
            await Navigation.PopAsync();
        }
		
    }

    private void ButtonEditar_Clicked(object sender, EventArgs e)
    {
        var selectedVendedor = (VendedorModel)BindingContext;
        if (selectedVendedor != null)
        {
            // Navegar a la página de detalles del vendedor seleccionado
            Navigation.PushAsync(new VendedorEditPage(_vendedorService) { BindingContext = selectedVendedor });
        }
    }
}