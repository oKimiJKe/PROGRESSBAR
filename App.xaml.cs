using PROGRESSBAR.Views;

namespace PROGRESSBAR;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        MainPage = new MainPage();
    }
}