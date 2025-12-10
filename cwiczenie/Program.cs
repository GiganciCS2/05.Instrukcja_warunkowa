namespace cwiczenie;

class Program
{
    static void Main(string[] args)
    {
        // Cz 1. Sprawdzenie warunku: Jeśli wynik jest w zakresie 90 a 100 pkt -> uczeń dostaje 5.
        Console.WriteLine("Podaj swój wynik z testu:");
        int wynik = int.TryParse(Console.ReadLine(), out int result) ? result : 0;

        if (wynik > 90 && wynik <= 100)
        {
            Console.WriteLine($"Twój wynik to {wynik}, otrzymujesz: 5");
        }
        else
        {
            Console.WriteLine($"Twój wynik to {wynik}, otrzymujesz ocenę niższą niż 5");
        }

        // Cz 2. Sprawdzenie warunku: Jeśli wynik jest w zakresie 90 a 100 pkt -> uczeń dostaje 5. W przeciwnym razie, przydziela pozostałe oceny w zalezności od zakresu / ZAGNIEŻDŻONY IF

        if (wynik > 90 && wynik <= 100)
        {
            Console.WriteLine($"Twój wynik to {wynik}, otrzymujesz: 5");
        }
        else if (wynik > 71 && wynik <= 90)
        {
            Console.WriteLine($"Twój wynik to {wynik}, otrzymujesz: 4");
        }
        else if (wynik > 51 && wynik <= 70)
        {
            Console.WriteLine($"Twój wynik to {wynik}, otrzymujesz: 3");
        }
        else if (wynik > 31 && wynik <= 50)
        {
            Console.WriteLine($"Twój wynik to {wynik}, otrzymujesz: 2");
        }
        else if (wynik > 0 && wynik <= 30)
        {
            Console.WriteLine($"Twój wynik to {wynik}, otrzymujesz: 1");
        }
        else
        {
            Console.WriteLine("ERROR: Wystąpił błąd - podano niewłaściwą wartość \n Akceptowane wartości to liczby całkowite z przedziału [0;100]");
        }
    }
}
