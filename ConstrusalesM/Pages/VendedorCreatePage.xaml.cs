using ConstrusalesM.Models;
using ConstrusalesM.Services;
using System.Threading.Tasks;

namespace ConstrusalesM.Pages;

public partial class VendedorCreatePage : ContentPage
{
	IVendedorService _vendedorService;
	public VendedorCreatePage(IVendedorService vendedorService)
	{
		InitializeComponent();
		_vendedorService = vendedorService;
    }

    private async void ButtonGuardar_Clicked(object sender, EventArgs e)
    {
		VendedorModel vendedor = new VendedorModel();
		//Recuperar los datos de los Entry y asignarlos a las propiedades del modelo
		if (EsValido())
		{
			vendedor.ven_nombre = EntryNombre.Text;
			vendedor.ven_paterno = EntryPaterno.Text;
			vendedor.ven_materno = EntryMaterno.Text;
			vendedor.ven_sucursalsuc_id = Int32.Parse(PickerSucursal.SelectedItem.ToString());
            vendedor.ven_rol = PickerRol.SelectedItem.ToString().Substring(0,1);
            vendedor.ven_clave_empleado = Int32.Parse(EntryEmpleado.Text);
			vendedor.ven_clave_agente = EntryAgente.Text;
			vendedor.ven_objetivo = double.Parse(EntryObjetivo.Text);
			vendedor.ven_estatus = SwitchStatus.IsToggled;

            ActivityIndicatorControl.IsRunning = true;
            await _vendedorService.SaveVendedorAsync(vendedor);
            await DisplayAlert("Guardar Vendedor", "Vendedor guardado exitosamente.", "OK");
            ActivityIndicatorControl.IsRunning = false;
            await Navigation.PopAsync();
        }
		else
		{ 			
			await DisplayAlert("Error", "No se pudo guardar el vendedor. Por favor, revise los datos ingresados.", "OK");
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
		if (!int.TryParse(EntryEmpleado.Text, out int claveEmpleado) || claveEmpleado <= 0) {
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