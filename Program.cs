using Avalonia;
using System;

namespace EksiSozlukClone;

internal sealed class Program
{
    // Uygulamanın ana giriş noktası (Main entry point)
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    // Avalonia yapılandırması
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
