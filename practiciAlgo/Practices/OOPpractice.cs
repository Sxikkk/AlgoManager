namespace practiciAlgo.Practices
{
    internal class OOPPractice : BasePractice
    {
        public OOPPractice() : base("Использование принципов ООП") { }

        private void Пример_Инкапсуляции_и_Абстракции()
        {
            Console.WriteLine("=== Пример инкапсуляции и абстракции ===\n");

            Rectangle rect = new Rectangle(10, 5);
            Circle circle = new Circle(7);

            rect.Display();
            circle.Display();

            Console.WriteLine($"\nПлощадь прямоугольника: {rect.Area():F2}");
            Console.WriteLine($"Площадь круга: {circle.Area():F2}");
        }

        private void Пример_Наследования_и_Полиморфизма()
        {
            Console.WriteLine("=== Пример наследования и полиморфизма ===\n");

            Shape[] shapes = new Shape[]
            {
                new Rectangle(8, 4),
                new Circle(6),
                new Triangle(3, 4, 5)
            };

            foreach (var shape in shapes)
            {
                shape.Display();
            }
        }

        private void Пример_Перегрузки_Методов()
        {
            Console.WriteLine("=== Перегрузка методов ===\n");

            Calculator calc = new Calculator();

            Console.WriteLine($"Сумма двух чисел: 5 + 3 = {calc.Add(5, 3)}");
            Console.WriteLine($"Сумма трёх чисел: 1 + 2 + 3 = {calc.Add(1, 2, 3)}");
            Console.WriteLine($"Конкатенация строк: {calc.Add("Привет", " мир!")}");
        }

        private void Пример_Перегрузки_Операторов()
        {
            Console.WriteLine("=== Перегрузка операторов ===\n");

            Vector v1 = new Vector(2, 3);
            Vector v2 = new Vector(5, 7);

            Vector sum = v1 + v2;
            Vector diff = v1 - v2;
            Vector scaled = v1 * 3;

            Console.WriteLine($"v1 = {v1}");
            Console.WriteLine($"v2 = {v2}");
            Console.WriteLine($"v1 + v2 = {sum}");
            Console.WriteLine($"v1 - v2 = {diff}");
            Console.WriteLine($"v1 * 3 = {scaled}");
        }

        private void Пример_Преобразования_Типов()
        {
            Console.WriteLine("=== Преобразование типов (явное и неявное) ===\n");

            Complex c1 = new Complex(3, 4);
            Complex c2 = 5.0;

            double module = (double)c1;

            Console.WriteLine($"c1 = {c1}");
            Console.WriteLine($"Модуль c1 = {module:F2}");
            Console.WriteLine($"c2 (из double) = {c2}");
        }

        private void Код_По_Блок_Схеме()
        {
            Console.WriteLine("Решение квадратного уравнения ax² + bx + c = 0\n");

            Console.Write("Введите a: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Введите b: ");
            double b = double.Parse(Console.ReadLine());

            Console.Write("Введите c: ");
            double c = double.Parse(Console.ReadLine());

            Console.WriteLine();

            if (a == 0)
            {
                if (b == 0)
                {
                    if (c == 0)
                    {
                        Console.WriteLine("x - любое");
                    }
                    else
                    {
                        Console.WriteLine("Нет решения");
                    }
                }
                else
                {
                    double x1 = -c / b;
                    Console.WriteLine($"x1 = {x1}");
                }
            }
            else
            {
                double D = b * b - 4 * a * c;

                if (D > 0)
                {
                    double sqrtD = Math.Sqrt(D);

                    double x1 = (-b + sqrtD) / (2 * a);
                    double x2 = (-b - sqrtD) / (2 * a);

                    Console.WriteLine($"x1 = {x1}");
                    Console.WriteLine($"x2 = {x2}");
                }
                else if (D == 0)
                {
                    double x1 = -b / (2 * a);
                    Console.WriteLine($"x1 = {x1}");
                }
                else
                {
                    Console.WriteLine("Нет решения");
                }
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }

    abstract class Shape
    {
        public abstract double Area();
        public virtual void Display()
        {
            Console.WriteLine($"Фигура: {GetType().Name}, Площадь = {Area():F2}");
        }
    }

    class Rectangle : Shape
    {
        private double width;
        private double height;

        public double Width
        {
            get => width;
            set => width = value > 0 ? value : throw new ArgumentException("Ширина должна быть положительной");
        }

        public double Height
        {
            get => height;
            set => height = value > 0 ? value : throw new ArgumentException("Высота должна быть положительной");
        }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public override double Area() => Width * Height;
    }

    class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius > 0 ? radius : throw new ArgumentException("Радиус должен быть положительным");
        }

        public override double Area() => Math.PI * Radius * Radius;
    }

    class Triangle : Shape
    {
        private double a, b, c;

        public Triangle(double a, double b, double c)
        {
            this.a = a; this.b = b; this.c = c;
        }

        public override double Area()
        {
            double s = (a + b + c) / 2;
            return Math.Sqrt(s * (s - a) * (s - b) * (s - c));
        }
    }

    class Calculator
    {
        public int Add(int a, int b) => a + b;
        public int Add(int a, int b, int c) => a + b + c;
        public string Add(string a, string b) => a + b;
    }

    class Vector
    {
        public double X { get; }
        public double Y { get; }

        public Vector(double x, double y)
        {
            X = x; Y = y;
        }

        public static Vector operator +(Vector a, Vector b) => new(a.X + b.X, a.Y + b.Y);
        public static Vector operator -(Vector a, Vector b) => new(a.X - b.X, a.Y - b.Y);
        public static Vector operator *(Vector v, double scalar) => new(v.X * scalar, v.Y * scalar);

        public override string ToString() => $"({X}, {Y})";
    }

    class Complex
    {
        public double Real { get; }
        public double Imag { get; }

        public Complex(double real, double imag)
        {
            Real = real;
            Imag = imag;
        }

        public static implicit operator Complex(double real) => new Complex(real, 0);

        public static explicit operator double(Complex c) => Math.Sqrt(c.Real * c.Real + c.Imag * c.Imag);

        public override string ToString() => Imag >= 0 ? $"{Real} + {Imag}i" : $"{Real} - {-Imag}i";
    }
}