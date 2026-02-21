using ConstrusalesM.Models;
using ConstrusalesM.Services;

namespace ConstrusalesM.Pages;

public partial class EmpresaCreatePage : ContentPage
{
	IEmpresaService _empresaService;
	public EmpresaCreatePage(IEmpresaService empresaService)
	{
		InitializeComponent();
		_empresaService = empresaService;
	}

    private async void ButtonGuardar_Clicked(object sender, EventArgs e)
    {
		EmpresaModel empresa = new EmpresaModel();
        
		if(EsValido())
		{
            //Recuperar los datos de los Entry y asignarlos a las propiedades de EmpresaModel
            empresa.emp_nombre = EntryNombre.Text;
            empresa.emp_tipo = EntryTipo.Text;
            empresa.emp_pais = EntryPais.Text;
            empresa.emp_cp = EntryCP.Text;
            empresa.emp_poblacion = EntryPoblacion.Text;
            empresa.emp_provincia = EntryProvincia.Text;
            empresa.emp_direccion = EntryDireccion.Text;
            empresa.emp_telefono = EntryTelefono.Text;
            empresa.emp_observaciones = EntryObservaciones.Text;
            empresa.emp_clasificacioncla_id = Int32.Parse(PickerClasificacion.SelectedItem.ToString());
            empresa.emp_web = EntryWeb.Text;
            empresa.emp_latitud = double.Parse(EntryLatitud.Text);
            empresa.emp_longitud = double.Parse(EntryLongitud.Text);
            empresa.emp_fecha_creacion = DatePickerFechaCreacion.Date;
            empresa.emp_estatus = SwitchStatus.IsToggled;


            ActivityIndicatorControl.IsRunning = true;
            await _empresaService.SaveEmpresaAsync(empresa);
            await DisplayAlert("Guardar Empresa", "Empresa guardada exitosamente.", "OK");
            ActivityIndicatorControl.IsRunning = false;
            await Navigation.PopAsync();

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