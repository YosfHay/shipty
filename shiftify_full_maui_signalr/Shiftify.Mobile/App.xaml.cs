using Microsoft.Maui.Controls;

namespace Shiftify.Mobile;

public partial class App : Application
{
    public App(LoginPage loginPage)
    {
        InitializeComponent();
        MainPage = new NavigationPage(loginPage);
    }
}
