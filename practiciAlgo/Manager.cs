using practiciAlgo.Interfaces;
using practiciAlgo.Practices;
using System.Reflection;

namespace practiciAlgo
{
    public class Manager
    {
        public List<Practice> Practices { get; }

        public Manager()
        {
            Practices = new List<Practice>();
        }

        public void Init()
        {
            var providers = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => typeof(IPractice).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
                .Select(t => (IPractice)Activator.CreateInstance(t)!);

            foreach (var provider in providers)
            {
                try
                {
                    var practice = provider.CreatePractice();
                    if (practice != null)
                        Practices.Add(practice);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при инициализации {provider.GetType().Name}: {ex.Message}");
                }
            }
        }
    }
}
