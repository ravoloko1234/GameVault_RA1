using System.Windows;
namespace FrontendWPF;
public partial class LoginWindow : Window
{
    public LoginWindow() => InitializeComponent();
    private async void Login_Click(object sender, RoutedEventArgs e)
    {
        try { ErrorText.Text = ""; if (await ApiClient.Login(UserBox.Text, PassBox.Password)) { new MainWindow().Show(); Close(); } else ErrorText.Text = "Credenciales incorrectas o API no disponible."; }
        catch (Exception ex) { ErrorText.Text = ex.Message; }
    }
    private async void Register_Click(object sender, RoutedEventArgs e)
    {
        try { ErrorText.Text = await ApiClient.Register(UserBox.Text, PassBox.Password); }
        catch (Exception ex) { ErrorText.Text = ex.Message; }
    }
}
