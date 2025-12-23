using System.Windows;
using practiciAlgo.Windows.UserManager.Models;

namespace practiciAlgo.Windows.UserManager.windows;

public partial class UserWindow : Window
{
    public UserWindow(User user)
    {
        InitializeComponent();
        DataContext = user;
    }
}