using System.Windows;
using practiciAlgo.Windows.UserManager.Models;
using Application = System.Windows.Application;
using UserControl = System.Windows.Controls.UserControl;

namespace practiciAlgo.Windows.UserManager.windows;
public partial class BaseUserControl : UserControl
{
    public static readonly DependencyProperty CurrentUserProperty =
        DependencyProperty.Register(nameof(CurrentUser), typeof(User), typeof(BaseUserControl),
            new PropertyMetadata(null));

    public User? CurrentUser
    {
        get => (User?)GetValue(CurrentUserProperty);
        set => SetValue(CurrentUserProperty, value);
    }

    public BaseUserControl()
    {
        InitializeComponent();
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        var loginWindow = Application.Current.Windows
            .OfType<LoginPage>()
            .FirstOrDefault();

        if (loginWindow != null)
        {
            loginWindow.Show();           
            loginWindow.WindowState = WindowState.Normal; 
            loginWindow.Activate();      
        }
        else
        {
            new LoginPage().Show();
        }

        Window.GetWindow(this)?.Close();
    }
}