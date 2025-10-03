namespace Felsökning
{
    internal class Program
    {
        //Louise Bladh, SUT25
        static void Main(string[] args)
        {
            //Det saknades ett semikolon och ett mellanslag
            int number = 2;

            if (number > 3)
            {
                Console.WriteLine("Talet är större än tre");
            }
            else if (number < 3)
            {
                Console.WriteLine("Talet är mindre än tre");
            }


            //Det fattades en jämförelseoperator. Nu skriver koden ut 1-100, för att det nu står: sålänge i (som är 1 och plussas på) är mindre än eller likamed 100.
            for (int i = 1; i <= 100; i++)
            {
                Console.WriteLine(i);
            }

            //Det fattades "++" på två ställen, för att räkna uppåt. Annars fortsätter i att vara 1 och j att vara 1.
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(j + " ");
                }
                Console.WriteLine();
            }

            //Det står inget i parantesen efter Console.Write
            int i = 1;
            while (i <= 5)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(j);
                }

                Console.WriteLine();
                i++;
            }

            //Vi behöver skriva break i case 1. Eftersom case 1 är tom går det automatiskt vidare till case 2, när ingen break finns.
            int i = 1;

            switch (i)
            {
                case 1:
                    Console.WriteLine("One");
                    break;
                case 2:
                    Console.WriteLine("Two");
                    break;
                default:
                    Console.WriteLine("Other");
                    break;
            }

            //Det fattas ett likamed-tecken för att det ska bli en jämförelseoperator, annars blir det en tilldelningsoperaor -du tilldelar i värdet 5. 
            int i = 10;

            if (i == 5)
            {
                Console.WriteLine("i är 5");
            }

        }


    }
}

