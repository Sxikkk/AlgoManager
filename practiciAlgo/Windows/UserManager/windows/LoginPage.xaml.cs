using System.Windows;
using practiciAlgo.Windows.UserManager.Models;
using MessageBox = System.Windows.MessageBox;

namespace practiciAlgo.Windows.UserManager.windows;

public partial class LoginPage : Window
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private void Login_Click(object sender, RoutedEventArgs e)
    {
        var user = UserStore.Users.FirstOrDefault(u =>
            u.Login == LoginBox.Text &&
            u.Password == PasswordBox.Password);

        if (user == null)
        {
            MessageBox.Show("Неверный логин или пароль");
            return;
        }

        Window window = user.Role switch
        {
            UserRole.Admin => new AdminControl(user),
            UserRole.Manager => new ManagerWindow(user),
            UserRole.User => new UserWindow(user),
            _ => throw new Exception()
        };

        window.Show();
        this.Hide();
    }
}