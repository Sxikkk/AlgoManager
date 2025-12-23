using System.Windows;
using practiciAlgo.Windows;
using practiciAlgo.Windows.UserManager;
using practiciAlgo.Windows.UserManager.windows;
using practiciAlgo.Windows.WpfProcessor;
using Application = System.Windows.Application;

namespace practiciAlgo.Practices;

public class WPFPractice() : BasePractice("Работа с WPF")
{
    void Открыть_WPF_редактор()
    {
        var window = new TextProcessorWpf();
        window.ShowDialog();
    }

    void Открыть_Логин()
    {
        var window = new LoginPage();
        window.ShowDialog();
    }
}