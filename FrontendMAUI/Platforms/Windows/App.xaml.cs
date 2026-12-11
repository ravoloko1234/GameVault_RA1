using Microsoft.Maui;
namespace FrontendMAUI.WinUI;
public partial class App : MauiWinUIApplication
{
    public App() => InitializeComponent();
    protected override MauiApp CreateMauiApp() => FrontendMAUI.MauiProgram.CreateMauiApp();
}
