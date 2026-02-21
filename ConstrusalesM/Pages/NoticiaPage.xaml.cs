using ConstrusalesM.Models;
using System.Text.Json;

namespace ConstrusalesM.Pages;

public partial class NoticiaPage : ContentPage
{
	public NoticiaPage()
	{
		InitializeComponent();
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
        // Cargar los datos de la noticia o realizar cualquier acción necesaria al mostrar la página
        ActivityIndicatorControl.IsRunning = true;
        var client = new HttpClient();
		var url = "https://softwium.com/api/books";
		var request = new HttpRequestMessage(HttpMethod.Get, url);
        //var noticiaData = await client.GetStringAsync("https://softwium.com/api/books").Result;
		var response = await client.SendAsync(request);
		var noticiaData = await response.Content.ReadAsStringAsync();
		
		if (noticiaData != null)
		{
			var noticias = JsonSerializer.Deserialize<List<NoticiaModel>>(noticiaData);
			if (noticias != null)
			{                
                // Mostrar los datos de la lista de noticias en el WebView
                string htmlContent = "<html><body>";
				foreach (var noticia in noticias)
				{
					htmlContent += $"<h2>{noticia.id}</h2>";
					htmlContent += $"<a href='https://www.google.com/search?q={noticia.title}&tbm=nws'><h3>Titulo: {noticia.title}</h3></a>";
					htmlContent += $"<p>Autor: {noticia.authors[0]}</p>";
				}
				htmlContent += "</body></html>";
				WebViewNoticia.Source = new HtmlWebViewSource();
				((HtmlWebViewSource)WebViewNoticia.Source).Html = htmlContent;
                
            }
		}
        ActivityIndicatorControl.IsRunning = false;

    }

	public async void ButtonCargar_Clicked(object sender, EventArgs e)
	{
		// Lógica para cargar los datos de la noticia o realizar cualquier acción necesaria al hacer clic en el botón
		ActivityIndicatorControl.IsRunning = true;
		var client = new HttpClient();
		var url = "https://softwium.com/api/books";
		var request = new HttpRequestMessage(HttpMethod.Get, url);
		//var noticiaData = await client.GetStringAsync("https://softwium.com/api/books").Result;
		var response = await client.SendAsync(request);
		var noticiaData = await response.Content.ReadAsStringAsync();
		
		if (noticiaData != null)
		{
			var noticias = JsonSerializer.Deserialize<List<NoticiaModel>>(noticiaData);
			if (noticias != null)
			{                
				// Mostrar los datos de la lista de noticias en el WebView
				string htmlContent = "<html><body>";
				foreach (var noticia in noticias)
				{
					htmlContent += $"<h3>{noticia.id}</h3>";
					htmlContent += $"<a href='https://www.google.com/search?q={noticia.title}&tbm=nws'><h3>Titulo: {noticia.title}</h3></a>";
					htmlContent += $"<p>Autor: {noticia.authors[0]}</p>";
				}
				htmlContent += "</body></html>";
				WebViewNoticia.Source = new HtmlWebViewSource();
				((HtmlWebViewSource)WebViewNoticia.Source).Html = htmlContent;
				
			}
		}
		ActivityIndicatorControl.IsRunning = false;
    }
}