using System;
using System.IO;

class Program
{
    static string[,] tabla;
    static int meret;
    static int xLepes = 0;
    static int oLepes = 0;

    static void Main()
    {
        bool fut = true;

        while (fut)
        {
            Console.Clear();

            Console.WriteLine("===== AMŐBA =====");
            Console.WriteLine("1 - Új játék");
            Console.WriteLine("2 - Tábla kiírás");
            Console.WriteLine("3 - X lépés");
            Console.WriteLine("4 - O lépés");
            Console.WriteLine("5 - Mentés");
            Console.WriteLine("6 - Betöltés");
            Console.WriteLine("7 - Statisztika");
            Console.WriteLine("8 - Győztes ellenőrzés");
            Console.WriteLine("0 - Kilépés");

            Console.Write("Választás: ");
            string valasz = Console.ReadLine();

            switch (valasz)
            {
                case "1":
                    UjJatek();
                    break;

                case "2":
                    TablaKiir();
                    break;

                case "3":
                    Lepes("X");
                    break;

                case "4":
                    Lepes("O");
                    break;

                case "5":
                    Mentes();
                    break;

                case "6":
                    Betoltes();
                    break;

                case "7":
                    Statisztika();
                    break;

                case "8":
                    Gyoztes();
                    break;

                case "0":
                    fut = false;
                    break;

                default:
                    Console.WriteLine("Hibás menü!");
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void UjJatek()
    {
        Console.Write("Tábla mérete: ");
        meret = int.Parse(Console.ReadLine());

        tabla = new string[meret, meret];

        for (int i = 0; i < meret; i++)
        {
            for (int j = 0; j < meret; j++)
            {
                tabla[i, j] = "-";
            }
        }
    }

    static void TablaKiir()
    {
        Console.Clear();

        for (int i = 0; i < meret; i++)
        {
            for (int j = 0; j < meret; j++)
            {
                Console.Write(tabla[i, j] + " ");
            }

            Console.WriteLine();
        }

        Console.ReadKey();
    }

    static void Lepes(string jel)
    {
        try
        {
            Console.Write("Sor: ");
            int sor = int.Parse(Console.ReadLine());

            Console.Write("Oszlop: ");
            int oszlop = int.Parse(Console.ReadLine());

            if (tabla[sor, oszlop] == "-")
            {
                tabla[sor, oszlop] = jel;

                if (jel == "X")
                {
                    xLepes++;
                }
                else
                {
                    oLepes++;
                }
            }
            else
            {
                Console.WriteLine("Foglalt mező!");
                Console.ReadKey();
            }
        }
        catch
        {
            Console.WriteLine("Hiba történt!");
            Console.ReadKey();
        }
    }

    static void Mentes()
    {
        StreamWriter sw = new StreamWriter("mentes.txt");

        sw.WriteLine(meret);

        for (int i = 0; i < meret; i++)
        {
            for (int j = 0; j < meret; j++)
            {
                sw.Write(tabla[i, j] + " ");
            }

            sw.WriteLine();
        }

        sw.Close();

        Console.WriteLine("Mentve!");
        Console.ReadKey();
    }

    static void Betoltes()
    {
        StreamReader sr = new StreamReader("mentes.txt");

        meret = int.Parse(sr.ReadLine());

        tabla = new string[meret, meret];

        for (int i = 0; i < meret; i++)
        {
            string[] sor = sr.ReadLine().Split(' ');

            for (int j = 0; j < meret; j++)
            {
                tabla[i, j] = sor[j];
            }
        }

        sr.Close();

        Console.WriteLine("Betöltve!");
        Console.ReadKey();
    }

    static void Statisztika()
    {
        Console.WriteLine("Tábla mérete: " + meret);
        Console.WriteLine("X lépések: " + xLepes);
        Console.WriteLine("O lépések: " + oLepes);

        Console.ReadKey();
    }

    static void Gyoztes()
    {
        for (int i = 0; i < meret; i++)
        {
            bool xNyert = true;
            bool oNyert = true;

            for (int j = 0; j < meret; j++)
            {
                if (tabla[i, j] != "X")
                {
                    xNyert = false;
                }

                if (tabla[i, j] != "O")
                {
                    oNyert = false;
                }
            }

            if (xNyert)
            {
                Console.WriteLine("X nyert!");
            }

            if (oNyert)
            {
                Console.WriteLine("O nyert!");
            }
        }

        Console.ReadKey();
    }
}
