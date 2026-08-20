using Microsoft.Extensions.Logging;
using AppDeTareas.Services;
using AppDeTareas.ViewModels;

namespace AppDeTareas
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

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<CategoriaService>();
            builder.Services.AddSingleton<TareaService>();
            builder.Services.AddSingleton<TareaViewModel>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<CategoriaViewModel>();
            builder.Services.AddSingleton<CategoriasPage>();


            return builder.Build();
        }
    }
}
