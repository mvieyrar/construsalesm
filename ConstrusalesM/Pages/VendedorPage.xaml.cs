using ConstrusalesM.Models;
using ConstrusalesM.Services;

namespace ConstrusalesM.Pages;

public partial class VendedorPage : ContentPage
{
	IVendedorService _vendedorService;
	
	public VendedorPage()
	{
		InitializeComponent();
		//_vendedorService = vendedorService;
        _vendedorService = new VendedorServiceWS();
    }

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		ActivityIndicatorControl.IsRunning = true;
        // Obtener la lista de vendedores al aparecer la página
        var vendedores = await _vendedorService.GetVendedoresAsync();
        VendedorCollectionView.ItemsSource = null; // Limpiar la fuente de datos antes de asignar la nueva lista
        VendedorCollectionView.ItemsSource = vendedores;
        ActivityIndicatorControl.IsRunning = false;
    }

    private void ButtonNuevo_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new VendedorCreatePage(_vendedorService));
    }

    private void VendedorCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selectedVendedor = e.CurrentSelection.FirstOrDefault() as VendedorModel;
        if (selectedVendedor != null)
        {
            // Navegar a la página de detalles del vendedor seleccionado
            Navigation.PushAsync(new VendedorDetailPage(_vendedorService) { BindingContext = selectedVendedor});
        }

    }
}