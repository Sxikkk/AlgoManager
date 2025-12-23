namespace practiciAlgo.Windows.UserManager.Models;

public class UserViewModel
{
    public string Name { get; }
    public string Login { get; }
    public string Password { get; }

    public UserViewModel(User user)
    {
        Name = user.Name;
        Login = user.Login;
        Password = user.Password;
    }
}