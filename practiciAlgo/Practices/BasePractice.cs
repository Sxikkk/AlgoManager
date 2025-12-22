// Файл: Practices/BasePractice.cs

using System.Diagnostics;
using System.IO;
using System.Reflection;
using practiciAlgo.Interfaces;

namespace practiciAlgo.Practices;

internal abstract class BasePractice(string practiceName) : IPractice
{
    private readonly string _practiceName = practiceName ?? throw new ArgumentNullException(nameof(practiceName));
    private static readonly string ReportsFolder = @"C:\work\AlgoManager\practiciAlgo\Reports";

    private string ReportFilePath => Path.Combine(ReportsFolder, $"{_practiceName}.docx");

    public Practice CreatePractice()
    {
        var practice = new Practice(_practiceName);

        AddPracticeMethods(practice);

        practice.AddMethod(Открыть_Отчет);

        return practice;
    }

    protected void AddPracticeMethods(Practice practice)
    {
        var methods = GetType().GetMethods(
                BindingFlags.Instance |
                BindingFlags.NonPublic
                | BindingFlags.Public
            )
            .Where(m => m.ReturnType == typeof(void) &&
                        m.GetParameters().Length == 0 &&
                        !m.IsSpecialName &&
                        !new[]
                        {
                            nameof(Открыть_Отчет),
                            nameof(CreatePractice),
                            nameof(AddPracticeMethods),
                            "Finalize"
                        }.Contains(
                            m.Name
                        )
            )
            .OrderBy(m => m.MetadataToken);

        foreach (var method in methods)
        {
            var action = (Action)Delegate.CreateDelegate(typeof(Action), this, method);
            practice.AddMethod(action);
        }
    }

    private void Открыть_Отчет()
    {
        Console.Clear();
        Console.WriteLine($"=== Открытие отчёта: {_practiceName} ===");

        string fullPath = ReportFilePath;

        if (!File.Exists(fullPath))
        {
            Console.WriteLine($"Файл отчёта не найден:\n{fullPath}");
            Console.WriteLine("\nУбедитесь, что файл существует в папке Reports.");
        }
        else
        {
            try
            {
                var startInfo = new ProcessStartInfo(fullPath)
                {
                    UseShellExecute = true
                };
                Process.Start(startInfo);
                Console.WriteLine("Отчёт успешно открыт в Microsoft Word.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при открытии файла: {ex.Message}");
            }
        }

        Console.WriteLine("\nНажмите Enter для возврата в меню...");
        Console.ReadLine();
    }
}