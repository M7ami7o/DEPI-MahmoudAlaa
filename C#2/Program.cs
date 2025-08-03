namespace C_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            start:
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();
            Console.Write("Enter number 1 :");
            double num1;
            double.TryParse(Console.ReadLine(),out num1);
            Console.Write("Enter number 2 :");
            double num2;
            double.TryParse(Console.ReadLine(), out num2);
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Clear();
            Console.Write("enter OP + * - / :");
            string x = Console.ReadLine().Trim();
            switch (x) {
                case "+" :
                    Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
                    break;
                case "-" :
                    Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
                    break;
                case "*" :
                    Console.WriteLine($"{num1} * {num2} = {num1 * num2}");
                    break;
                case "/" :
                    if(num2 == 0)
                    {
                        Console.WriteLine("can't devide by 0");
                        Console.WriteLine("press any key to restart.");
                        Console.ReadLine();
                        goto start;
                    }
                    else
                    {
                        Console.WriteLine($"{num1} / {num2} = {num1 / num2}");
                    }
                    break;
                default:
                    Console.WriteLine("enter right operator :");
                    break;
                     
            }
            Console.WriteLine("press any key to restart.");
            Console.ReadLine();
            Console.Clear ();
            goto start;
        }
    }
}
