using ConstrusalesM.Models;
using ConstrusalesM.Services;

namespace ConstrusalesM.Pages;

public partial class ContactoCreatePage : ContentPage
{
	IContactoService _contactoService;
    public ContactoCreatePage(IContactoService contactoService)
	{
		InitializeComponent();
		_contactoService = contactoService;
    }

    private async void ButtonGuardar_Clicked(object sender, EventArgs e)
    {
        ContactoModel contacto = new ContactoModel();

        if (EsValido())
        {
            //Recuperar los datos de los Entry y asignarlos a las propiedades de ContactoModel
            contacto.con_nombre = EntryNombre.Text;
            contacto.con_paterno = EntryPaterno.Text;
            contacto.con_materno = EntryMaterno.Text;
            contacto.con_empresa = EntryEmpresa.Text;
            contacto.con_regionreg_id = Int32.Parse(PickerRegion.SelectedItem.ToString());
            contacto.con_red_social = EntryRed.Text;
            contacto.con_genero = PickerGenero.SelectedItem.ToString();
            contacto.con_disponibilidad_matutino = SwitchMatutino.IsToggled;
            contacto.con_disponibilidad_vespertino = SwitchVespertino.IsToggled;
            contacto.con_fecha_creacion = DatePickerFechaCreacion.Date;
            contacto.con_peso = double.Parse(EntryPeso.Text);
            contacto.con_comentario = EntryComentario.Text;
            contacto.con_estatus = SwitchStatus.IsToggled;
            
            ActivityIndicatorControl.IsRunning = true;
            await _contactoService.SaveContactoAsync(contacto);
            await DisplayAlert("Guardar Contacto", "Contacto guardado exitosamente.", "OK");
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
        /*
        // Empresa es obligatorio
        if (PickerEmpresa.SelectedItem == null)
        {
            DisplayAlert("Validación", "La empresa es obligatoria.", "OK");
            return false;
        }
        */
        return true;
    }
}