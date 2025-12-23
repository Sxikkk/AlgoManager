namespace practiciAlgo.Windows.UserManager.Models;

public class User
{
    public string Login { get; set; }
    public string Password { get; set; }
    public string Name { get; set; }
    public UserRole Role { get; set; }
}