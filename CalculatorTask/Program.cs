public delegate double Calculate(double a, double b);
namespace CalculatorTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1. + ");
            Console.WriteLine("2. - ");
            Console.WriteLine("3. * ");
            Console.WriteLine("4. / ");
            Console.Write("Enter a choice: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Calculate(5, 6, Add);
                    break;
                case "2":
                    Calculate(16, 5, Remove);
                    break;
                case "3":
                    Calculate(6, 5, Multiply);
                    break;
                case "4":
                    Calculate(6, 3, Divide);
                    break;
                default:
                    Console.WriteLine("Invalid option!");
                    break;
            }
        }

        public static void Calculate(double a, double b, Calculate result)
        {
            Console.WriteLine(result(a, b));
        }


        public static double Add(double a, double b)
        {
            return (a + b);
        }

        public static double Remove(double a, double b)
        {
            return a - b;
        }

        public static double Multiply(double a, double b)
        {
            return (a * b);
        }

        public static double Divide(double a, double b)
        {
            return a / b;
        }
    }
}
