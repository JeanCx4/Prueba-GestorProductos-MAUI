using Microsoft.Extensions.Logging;
using Prueba.Data;

namespace Prueba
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

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "prueba.db3");
            builder.Services.AddSingleton(new BaseDatos(dbPath));
    
#if DEBUG
            builder.Logging.AddDebug();
#endif

            var mauiApp = builder.Build();
            App.ServiceProvider = mauiApp.Services;
            return mauiApp;
        }
    }
}
