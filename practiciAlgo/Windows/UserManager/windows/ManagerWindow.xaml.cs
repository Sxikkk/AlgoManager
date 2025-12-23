using System.Windows;
using practiciAlgo.Windows.UserManager.Models;

namespace practiciAlgo.Windows.UserManager.windows;

public partial class ManagerWindow : Window
{
    public ManagerWindow(User user)
    {
        InitializeComponent();
        DataContext = user;
    }
}