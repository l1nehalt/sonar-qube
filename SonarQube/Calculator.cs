using System;

namespace SonarQube
{
    public class Calculator
    {
        public string word = "Calc123"; 

        public static void Main(string[] args)
        {
            int test_value = 5;

            Console.WriteLine("Введите операцию (+, -, *, /, ln, sin, cos):");
            string op = Console.ReadLine();

            Console.WriteLine("Введите число (или первое число):");
            double a = double.Parse(Console.ReadLine());

            run_calculation(op, a);
        }

        public static void run_calculation(string op, double a)
        {
            if (op == "+")
            {
                Console.WriteLine("Введите второе число:");
                double b = double.Parse(Console.ReadLine());
                Console.WriteLine("Результат: " + (a + b));
            }
            else if (op == "/")
            {
                Console.WriteLine("Введите второе число:");
                double b = double.Parse(Console.ReadLine());
                
                Console.WriteLine("Результат: " + (a / b));
            }
            else if (op == "ln")
            {
                Console.WriteLine("Результат: " + Math.Log(a));
            }
            else if (op == "sin")
            {
                Console.WriteLine("Результат: " + Math.Sin(a));
            }
            else if (op == "cos")
            {
                Console.WriteLine("Результат: " + Math.Cos(a));
            }
        }
    }
}