namespace C_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] arr = { 10, 20, 30 };
            Console.WriteLine(sum(arr));
            Console.WriteLine(sum(10,20,30));

            Console.WriteLine(sub(arr));
            Console.WriteLine(sub(10, 20, 30));

            Console.WriteLine(mult(arr));
            Console.WriteLine(mult(10, 20, 30));

            Console.WriteLine(div(arr));
            Console.WriteLine(div(100, 5, 2));

            Console.WriteLine(iseven(5));

            Console.WriteLine(isodd(5));
            primenums(0, 30);
        }
        static double sum(params double[] a)
        {
            if (a.Length == 0)
                return 0;
            double sum = 0;
            for (int i = 0; i < a.Length; i++)
            {
                sum += a[i];
            }
            return sum;
        }

        static double sub(params double[] a)
        {
            if (a.Length == 0)
                return 0;
            double sub = 0;
            for (int i = 0; i < a.Length; i++)
            {
                sub -= a[i];
            }
            return sub;
        }

        static double mult (params double[] a)
        {
            if (a.Length == 0)
                return 0;
            double mult = 1;
            for (int i = 0; i < a.Length; i++)
            {
                mult *= a[i];
            }
            return mult;
        }

        static double div(params double[] a)
        {
            if (a.Length == 0)
                return 0;
            double div = a[0];
            for (int i = 1; i < a.Length; i++)
            {
                if (a[i] == 0)
                {
                    Console.WriteLine("can't divide by zero");
                    return double.NaN;
                }
                div /= a[i];
            }
            return div;
        }


        static bool iseven(int num)
        {
            return (num%2 == 0);
        }
        static bool isodd(int num)
        {
            return (num % 2 != 0);
        }


        static void primenums(int start , int end)
        {
            if (end < 2)
            {
                Console.Write("no prime numbers.");
                return;
            }
            Console.Write("prime numbers : ");
            if (start < 2)
            {
                start = 2;
            }
            for (int i = start; i <= end; i++) {
                bool isprime = true;
                for (int j = start; j < i; j++)
                {
                    if (i % j == 0)
                    {
                        isprime = false;
                        break;
                    }

                }
                if (isprime) { Console.Write(i + " "); }
            }
            Console.WriteLine("");
        }
    }
}