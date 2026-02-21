using ConstrusalesM.Services;

namespace ConstrusalesM.Pages;

public partial class EmpresaEditPage : ContentPage
{
    IEmpresaService _empresaService;
    public EmpresaEditPage(IEmpresaService empresaService)
	{
		InitializeComponent();
        _empresaService = empresaService;
    }

    private async void ButtonGuardar_Clicked(object sender, EventArgs e)
    {
        var empresa = (Models.EmpresaModel)BindingContext;
        if (EsValido())
        {
            ActivityIndicatorControl.IsRunning = true;
            await _empresaService.UpdateEmpresaAsync(empresa);
            await DisplayAlert("Actualizar Empresa", "Empresa actualizada exitosamente.", "OK");
            // Navegar de regreso a EmpresaPage
            await Navigation.PushAsync(new EmpresaPage());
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

        // Clave de clasificacion es obligatorio
        if (PickerClasificacion.SelectedItem == null)
        {
            DisplayAlert("Validación", "La clave de clasificación es obligatoria.", "OK");
            return false;
        }

        // Clave de clasificación es obligatorio y debe ser un número entero
        if (!int.TryParse(PickerClasificacion.SelectedItem.ToString(), out int clasificacionId) || clasificacionId <= 0)
        {
            DisplayAlert("Validación", "La clave de clasificación es obligatoria y debe ser un número entero positivo.", "OK");
            return false;
        }

        // Latitud y longitud deben ser números válidos
        if (!double.TryParse(EntryLatitud.Text, out double latitud) || !double.TryParse(EntryLongitud.Text, out double longitud))
        {
            DisplayAlert("Validación", "La latitud y longitud deben ser números válidos.", "OK");
            return false;
        }

        return true;
    }
}