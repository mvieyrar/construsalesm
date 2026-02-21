using ConstrusalesM.Services;

namespace ConstrusalesM.Pages;

public partial class EmpresaPage : ContentPage
{
	IEmpresaService _empresaService;
    public EmpresaPage()
    {
        InitializeComponent();
        _empresaService = new EmpresaServiceWS();
        //_empresaService = new EmpresaService(Path.Combine(FileSystem.AppDataDirectory, "construsales.db3"));
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        ActivityIndicatorControl.IsRunning = true;
        // Obtener la lista de empresas al aparecer la página
        var empresas = await _empresaService.GetEmpresasAsync();
        EmpresaCollectionView.ItemsSource = null; // Limpiar la fuente de datos antes de asignar la nueva lista
        EmpresaCollectionView.ItemsSource = empresas;
        ActivityIndicatorControl.IsRunning = false;
    }

    private void ButtonNuevo_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new EmpresaCreatePage(_empresaService));
    }

    private void EmpresaCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selectedEmpresa = e.CurrentSelection.FirstOrDefault() as Models.EmpresaModel;
        if (selectedEmpresa != null)
        {
            // Navegar a la página de detalles de la empresa seleccionada
            Navigation.PushAsync(new EmpresaDetailPage(_empresaService) { BindingContext = selectedEmpresa });
        }
    }
}