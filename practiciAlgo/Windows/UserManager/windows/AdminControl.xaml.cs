using System.Windows;
using practiciAlgo.Windows.UserManager.Models;

namespace practiciAlgo.Windows.UserManager.windows;

public partial class AdminControl : Window
{
    public AdminControl(User user)
    {
        InitializeComponent();
        DataContext = user;
    }
}