using ConstrusalesM.Models;
using ConstrusalesM.Services;

namespace ConstrusalesM.Pages;

public partial class EmpresaDetailPage : ContentPage
{
    private IEmpresaService _empresaService;
    public EmpresaDetailPage(IEmpresaService empresaService)
	{
		InitializeComponent();
        _empresaService = empresaService;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Cargar los detalles de la empresa utilizando _empresaService
        EmpresaModel empresa = null;
        empresa = (EmpresaModel)BindingContext;
    }

    private void ButtonEditar_Clicked(object sender, EventArgs e)
    {
        var selectedVendedor = (EmpresaModel)BindingContext;
        if (selectedVendedor != null)
        {
            // Navegar a la página de detalles del vendedor seleccionado
            Navigation.PushAsync(new EmpresaEditPage(_empresaService) { BindingContext = selectedVendedor });
        }
    }

    private async void ButtonEliminar_Clicked(object sender, EventArgs e)
    {
        bool confirmacion = await DisplayAlert("Eliminar Empresa", "¿Estás seguro de que deseas eliminar esta empresa?", "Sí", "No");
        // Lógica para eliminar la empresa utilizando _empresaService
        if (confirmacion)
        {
            await _empresaService.DeleteEmpresaAsync(((EmpresaModel)BindingContext).emp_id);
            await Navigation.PopAsync();
        }
    }
}