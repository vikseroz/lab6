using System;
using System.Globalization;
using System.Linq;

class Program
{
    static void Main()
    {
        CultureInfo.CurrentCulture = new CultureInfo("pl-PL");

        int[] ekwipunek = { 120, 45, 80, 250, 15, 90, 300, 45 };
        Console.WriteLine("Ekwipunek: " + string.Join(" ", ekwipunek));
        Console.WriteLine("Łączna wartość: " + ekwipunek.Sum());
        Console.WriteLine("Najmniejsza wartość: " + ekwipunek.Min());
        Console.WriteLine("Największa wartość: " + ekwipunek.Max());

        double srednia = Math.Round(ekwipunek.Average(), 2, MidpointRounding.AwayFromZero);
        Console.WriteLine($"Średnia wartość: {srednia:F2}");

        int minimalnaWartosc = WczytajMinimum();
        int[] przedmioty = FiltrujEkwipunek(ekwipunek, minimalnaWartosc);

        if (przedmioty.Length == 0)
            Console.WriteLine("Brak przedmiotów spełniających warunek.");
        else
            Console.WriteLine("Przedmioty: " + string.Join(" ", przedmioty));

        Console.WriteLine("Liczba przedmiotów: " + przedmioty.Count());
        Console.WriteLine("Łączna wartość: " + przedmioty.Sum());

        Console.WriteLine();
        int[] nominaly = { 100, 50, 20, 10, 5, 2, 1 };
        double kwota = WczytajKwote();
        RozmienZloto(kwota, nominaly);

        Console.WriteLine();
        Console.Write("Podaj inskrypcję: ");
        string oryginal = Console.ReadLine() ?? "";
        string tekst = NormalizujNapis(oryginal);
        string odwrocony = OdwrocNapis(tekst);
        bool palindrom = CzyPalindrom(tekst, 0, tekst.Length - 1);

        Console.WriteLine("Napis oryginalny: " + oryginal);
        Console.WriteLine("Napis znormalizowany: " + tekst);
        Console.WriteLine("Napis odwrócony: " + odwrocony);
        Console.WriteLine("Czy jest palindromem: " + (palindrom ? "TAK" : "NIE"));
    }

    static int WczytajMinimum()
    {
        int minimum;
        Console.Write("Podaj minimalną wartość: ");
        while (!int.TryParse(Console.ReadLine(), out minimum) || minimum < 0)
        {
            Console.Write("Podaj liczbę całkowitą nie mniejszą niż 0: ");
        }
        return minimum;
    }

    static int[] FiltrujEkwipunek(int[] dane, int minimalnaWartosc)
    {
        return dane.Where(x => x >= minimalnaWartosc)
                   .OrderByDescending(x => x)
                   .ToArray();
    }

    static double WczytajKwote()
    {
        double kwota;
        Console.Write("Podaj ilość złota: ");
        string tekst = Console.ReadLine() ?? "";
        while (!double.TryParse(tekst.Replace('.', ','), out kwota) ||
               !double.IsFinite(kwota) || kwota <= 0)
        {
            Console.Write("Podaj dodatnią ilość złota: ");
            tekst = Console.ReadLine() ?? "";
        }
        return kwota;
    }

    static void RozmienZloto(double kwota, int[] nominaly)
    {
        if (kwota == 0 || nominaly.Length == 0)
        {
            Console.WriteLine($"Reszta: {kwota:F2}");
            return;
        }

        int nominal = nominaly[0];
        double liczbaMonet = Math.Floor(kwota / nominal);

        if (liczbaMonet > 0)
        {
            string nazwa = "monet";
            if (liczbaMonet == 1)
                nazwa = "moneta";
            else if (liczbaMonet % 10 >= 2 && liczbaMonet % 10 <= 4 &&
                     (liczbaMonet % 100 < 12 || liczbaMonet % 100 > 14))
                nazwa = "monety";

            Console.WriteLine($"Nominał {nominal}: {liczbaMonet:F0} {nazwa}");
        }

        RozmienZloto(kwota % nominal, nominaly[1..]);
    }

    static string NormalizujNapis(string tekst)
    {
        char[] znaki = tekst.Where(c => char.IsLetterOrDigit(c))
                            .Select(c => char.ToLowerInvariant(c))
                            .ToArray();
        return new string(znaki);
    }

    static string OdwrocNapis(string tekst)
    {
        if (tekst.Length <= 1)
            return tekst;

        return OdwrocNapis(tekst[1..]) + tekst[0];
    }

    static bool CzyPalindrom(string tekst, int lewy, int prawy)
    {
        if (lewy >= prawy)
            return true;

        if (tekst[lewy] != tekst[prawy])
            return false;

        return CzyPalindrom(tekst, lewy + 1, prawy - 1);
    }
}
