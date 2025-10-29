using practiciAlgo.Practices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace practiciAlgo
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            Manager manager = new Manager();
            manager.Init();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Менеджер практик по алгоритмизации — Кушнарев Кирилл, 3вб1");
                Console.WriteLine("\nВыберите практику (0 — выход):");

                for (int i = 0; i < manager.Practices.Count; i++)
                    Console.WriteLine($"{i + 1} — {manager.Practices[i].PracticeName}");

                Console.Write("\n> ");
                if (!int.TryParse(Console.ReadLine(), out int practiceIndex) || practiceIndex == 0)
                    break;

                if (practiceIndex < 1 || practiceIndex > manager.Practices.Count)
                    continue;

                Practice currentPractice = manager.Practices[practiceIndex - 1];

                while (true)
                {
                    Console.Clear();
                    Console.WriteLine($"Практика: {currentPractice.PracticeName}");
                    Console.WriteLine("Выберите задание (0 — назад):");

                    var methods = currentPractice.Methods.ToList();
                    for (int i = 0; i < methods.Count; i++)
                        Console.WriteLine($"{i + 1} — {methods[i].Key}");

                    Console.Write("\n> ");
                    if (!int.TryParse(Console.ReadLine(), out int taskIndex) || taskIndex == 0)
                        break;

                    if (taskIndex < 1 || taskIndex > methods.Count)
                        continue;

                    Console.Clear();
                    try
                    {
                        currentPractice.InvokeMethod(taskIndex - 1);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка при выполнении: {ex.Message}");
                    }

                    Console.WriteLine("\nНажмите любую клавишу для возврата к заданиям...");
                    Console.ReadKey();
                }
            }
        }
    }
}
