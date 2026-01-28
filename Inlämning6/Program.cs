using System;
namespace upg6
{
    class Program
    {
        static void Main(string[] args)
        {
            beställning p1 = new beställning();

            p1.Meny();
        }
    }
    class beställning
    {
        public int prisalla = 0;
        public int antal;
        public int pris;
        public int val;
        public int PrisCo = 100;
        public int Prispe = 50;
        public int PrisRe = 50;
        public int PrisJo = 10;
        public string antalCo;
        public string antalpe;
        public string antalRe;
        public string antalJo;
        public void Meny()
        {
            Console.WriteLine("Välkommen! Gör din beställning:");

            while (val != 5)
            {
                
                Console.WriteLine("1. Pina Colada");
                Console.WriteLine("2. Persika iste");
                Console.WriteLine("3. Redbull");
                Console.WriteLine("4. Jordgubbe");
                Console.WriteLine("5. Gå till kassa");
                val = int.Parse(Console.ReadLine());


                switch (val)
                {
                    case 1:
                        Colada();
                        break;

                    case 2:
                        Persika();
                        break;

                    case 3:
                        Redbull();
                        break;

                    case 4:
                        Jordgubbe();
                        break;

                    case 5:
                        break;
                }
                Console.WriteLine();
            }
            PrisBeställning();
        }

        public void Colada()
        {
            Console.WriteLine("Hur många Pina Coladas vill du köpa?");
            antal = int.Parse(Console.ReadLine());

            pris = antal * PrisCo;
            prisalla = prisalla + pris;

            antalCo = antal + " Pina coladas";

            Console.WriteLine($"{antal} kostar {pris} kr.");
        }

        public void Persika()
        {
            Console.WriteLine("Hur många persika iste vill du köpa?");
            antal = int.Parse(Console.ReadLine());

            pris = antal * Prispe;
            prisalla = prisalla + pris;

            antalpe = antal + " persika iste";

            Console.WriteLine($"{antal} kostar {pris} kr.");
        }

        public void Redbull()
        {
            Console.WriteLine("Hur många Redbulls vill du köpa?");
            antal = int.Parse(Console.ReadLine());

            pris = antal * PrisRe;
            prisalla = prisalla + pris;

            antalRe = antal + " redbulls";

            Console.WriteLine($"{antal} kostar {pris} kr.");
        }

        public void Jordgubbe()
        {
            Console.WriteLine("Hur många Jordgubbar (styckpris) vill du köpa?");
            antal = int.Parse(Console.ReadLine());

            pris = antal * PrisJo;
            prisalla = prisalla + pris;

            antalJo = antal + " Jordgubbar";

            Console.WriteLine($"{antal} kostar {pris} kr.");
        }

        public void PrisBeställning()
        {
            Console.WriteLine("Din beställning är:");
            Console.WriteLine(antalCo);
            Console.WriteLine(antalpe);
            Console.WriteLine(antalRe);
            Console.WriteLine(antalJo);
            Console.WriteLine();
            Console.WriteLine($"Priset är: {prisalla}");
        }
    }
}