using System.Reflection;

namespace practiciAlgo
{
    public class Practice
    {
        public Dictionary<string, Action> Methods { get; }
        public string PracticeName { get; }

        public Practice(string practiceName)
        {
            Methods = new Dictionary<string, Action>();
            PracticeName = practiceName;
        }

        public void AddMethod(Action method)
        {
            if (method == null)
                throw new ArgumentNullException(nameof(method));

            Methods.Add(method.GetMethodInfo().Name, method);
        }

        public void InvokeMethod(int index)
        {
            Methods.ElementAt(index).Value.Invoke();
        }
    }
}
