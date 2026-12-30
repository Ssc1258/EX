namespace Day01_HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Day01");

            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine("");
            }

            Console.WriteLine("");

            for (int i = 0; i < 5; i++)
            {
                for (int j = i; j < 4; j++)
                {
                    Console.Write(" ");
                }

                for (int j = 0; j <= i*2; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine("");
            }

            Console.WriteLine("");

            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write($"{j}");
                }
                Console.WriteLine("");
            }

            Console.WriteLine("");

            for (int i = 1; i <= 5; i++)
            {
                for (int j = i; j < 5; j++)
                {
                    Console.Write(" ");
                }

                for (int j = 1; j <= i; j++)
                {
                    Console.Write($"{j}");
                }

                for (int j = i-1                                                                                                                                                                                                                                                                                                                                  ; j > 0; j--)
                {
                    Console.Write($"{j}");
                }


                Console.WriteLine("");

            }

            Console.ReadKey();
        }
    }
}