namespace zadanie2;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("\n=================\nKALKULATOR\n=================\n");
        Console.WriteLine("Wybierz operację, podając numer: \n [1] - Dodawanie \n [2] - Odejmowanie \n [3] Mnożenie \n [4] Dzielenie \n [0] Koniec programu \n\n");
        Console.WriteLine("Twój wybór: ");
        int operacja = int.TryParse(Console.ReadLine(), out int op) ? op : 404;

        if (operacja == 0)
        {
            Environment.Exit(0);
        }
        else if(operacja == 404 || operacja > 4 || operacja < 0)
        {
            Console.WriteLine("ERROR: Wybrano niewłaściwą opcję! Dozwolone tylko wartości całkowite z przedziału 0-4");
            return;
        }

        Console.WriteLine("Podaj wartość pierwszej liczby:");
        float a = float.TryParse(Console.ReadLine(), out float l1) ? l1 : 0f;

        Console.WriteLine("Podaj wartość drugiej liczby:");
        float b = float.TryParse(Console.ReadLine(), out float l2) ? l2 : 0f;

        if (operacja == 1)
        {
            Console.WriteLine($"{a} + {b} = {a + b}");
        }
        else if (operacja == 2)
        {
            Console.WriteLine($"{a} - {b} = {a - b}");
        }
        else if (operacja == 3)
        {
            Console.WriteLine($"{a} * {b} = {a * b}");
        }
        else if (operacja == 4)
        {
            if (b == 0f)
            {
                Console.WriteLine("Nie można dzielić przez 0!");
            }
            else
            {
                Console.WriteLine($"{a} / {b} = {a / b}");
            }
        }
        else
        {
            Console.WriteLine("ERROR: Wybrano niewłaściwą opcję! Dozwolone tylko wartości całkowite z przedziału 0-4");
        }
    }
}
