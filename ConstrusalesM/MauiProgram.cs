using ConstrusalesM.Services;
using Microsoft.Extensions.Logging;

namespace ConstrusalesM
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            //Añadir dbPath al contenedor de servicios
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "construsales.db3");

            // Añadir servicio VendedorService al contenedor de servicios
            builder.Services.AddSingleton(x => new VendedorService(dbPath));

            // Añadir servicio EmpresaService al contenedor de servicios
            builder.Services.AddSingleton(x => new EmpresaService(dbPath));

            // Añadir servicio ContactoService al contenedor de servicios
            builder.Services.AddSingleton(x => new ContactoService(dbPath));                       

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
