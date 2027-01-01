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
}
