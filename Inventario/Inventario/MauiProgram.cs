using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;
using UraniumUI;


#if WINDOWS
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Windows.Graphics;
using WinRT.Interop;
#endif
namespace Inventario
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
                    fonts.AddFontAwesomeIconFonts();
                });

#if DEBUG
#if WINDOWS
            builder.UseMauiApp<App>()
                   .ConfigureLifecycleEvents(events =>
                   {
                       events.AddWindows(windows =>
                       {
                           windows.OnWindowCreated(window =>
                              {
                                  var hwdn = WindowNative.GetWindowHandle(window);
                                  var id = Win32Interop.GetWindowIdFromWindow(hwdn);
                                  var appWindow = AppWindow.GetFromWindowId(id);
                                  //tamaño inicial de la ventana
                                  appWindow.Resize(new Windows.Graphics.SizeInt32(400, 600));
                                  if(appWindow.Presenter is OverlappedPresenter presenter)
                                  {
                                      presenter.SetBorderAndTitleBar(false, false);
                                      //Tamaño minimo
                                      presenter.PreferredMinimumHeight = 600;
                                      presenter.PreferredMinimumWidth = 400;

                                      //tamaño maximo 
                                      presenter.PreferredMaximumHeight = 600;
                                      presenter.PreferredMaximumWidth = 400;
                                  }
                                 // window.ExtendsContentIntoTitleBar = true;
                                  window.SetTitleBar(null);
                              });
                       });
                   });
#endif

            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
