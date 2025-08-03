namespace C_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("enter number 1 :");
            double num1 = double.Parse(Console.ReadLine());
            Console.Write("enter number 2 :");
            double num2 = double.Parse(Console.ReadLine());
            Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
            Console.WriteLine($"{num1} * {num2} = {num1 * num2}");
            Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
            Console.WriteLine($"{num1} / {num2} = {num1 / num2}");

        }
    }
}
