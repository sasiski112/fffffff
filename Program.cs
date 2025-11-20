namespace githubler
{
    internal class Program


    {
        static void Main(string[] args)
        {
            Console.Write("Sisesta kõrgus: ");
            int h = int.Parse(Console.ReadLine());

            int rida = 1;

            while (rida <= h)
            {
                int space = h - rida;
                while (space > 0)
                {
                    Console.Write("");
                    space--;
                }

                int stars = 1;
                while (stars <= (2 * rida - 1))
                {
                    Console.Write("*");
                    stars++;
                }

                Console.WriteLine();
                rida++;
            }
        }
    }
}

 