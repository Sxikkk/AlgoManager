using practiciAlgo.Windows.UserManager.Models;

namespace practiciAlgo.Windows.UserManager;

public static class UserStore
{
    public static readonly List<User> Users = new()
    {
        new User
        {
            Login = "admin",
            Password = "admin123",
            Name = "Администратор",
            Role = UserRole.Admin
        },
        new User
        {
            Login = "manager",
            Password = "manager123",
            Name = "Менеджер",
            Role = UserRole.Manager
        },
        new User
        {
            Login = "user",
            Password = "user123",
            Name = "Пользователь",
            Role = UserRole.User
        }
    };
}
