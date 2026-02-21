using ConstrusalesM.Services;

namespace ConstrusalesM.Pages;

public partial class VendedorEditPage : ContentPage
{
	IVendedorService _vendedorService;

	public VendedorEditPage(IVendedorService vendedorService)
	{
		InitializeComponent();
		_vendedorService = vendedorService;
	}
	private async void ButtonGuardar_Clicked(object sender, EventArgs e)
    {
		var vendedor = (Models.VendedorModel)BindingContext;
		if (EsValido())
		{
			ActivityIndicatorControl.IsRunning = true;
            await _vendedorService.UpdateVendedorAsync(vendedor);
			await DisplayAlert("Actualizar Vendedor", "Vendedor actualizado exitosamente.", "OK");
            //await Navigation.PopAsync();
            // Navegar de regreso a VendedorPage
            //await Navigation.PushAsync(new VendedorPage(_vendedorService));
            await Navigation.PushAsync(new VendedorPage());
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

        // Clave de empleado es obligatorio y debe ser un número entero
        if (!int.TryParse(EntryEmpleado.Text, out int claveEmpleado) || claveEmpleado <= 0)
        {
            DisplayAlert("Validación", "La clave de empleado es obligatoria y debe ser un número entero positivo.", "OK");
            return false;
        }

        // Clave de agente es obligatorio
        if (string.IsNullOrWhiteSpace(EntryAgente.Text))
        {
            DisplayAlert("Validación", "La clave de agente es obligatoria.", "OK");
            return false;
        }

        // Objetivo debe ser un número positivo
        if (!double.TryParse(EntryObjetivo.Text, out double objetivo) || objetivo < 0)
        {
            DisplayActionSheet("Validación", "OK", null, "El objetivo debe ser un número positivo.");
            return false;
        }

        return true;
    }
}