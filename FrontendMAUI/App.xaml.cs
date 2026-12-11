namespace FrontendMAUI;
public partial class App : Application
{
    public App(HttpClient http) { InitializeComponent(); MainPage = new NavigationPage(new LoginPage(http)); }
}
