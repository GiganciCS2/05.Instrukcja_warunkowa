namespace zadanie1;

class Program
{
    static void Main(string[] args)
    {
        double a, b, c;

        Console.WriteLine("Podaj długość pierwszego boku:");
        a = double.TryParse(Console.ReadLine(), out double a2) ? a2 : 0d;

        Console.WriteLine("Podaj długość drugiego boku:");
        b = double.TryParse(Console.ReadLine(), out double b2) ? b2 : 0d;

        Console.WriteLine("Podaj długość trzeciego boku:");
        c = double.TryParse(Console.ReadLine(), out double c2) ? c2 : 0d;

        if ((a + b > c) && (a + c > b) && (b + c > a))
        {
            Console.WriteLine($"Dla odcinków od długościach {a} cm, {b} cm oraz {c} cm można zbudować trójkąt");
            if (((a == b) || (a == c) || (b == a) || (b == c)) && !(a == b && b == c && a == c))
            {
                Console.WriteLine("Trójkąt jest równoramienny");
            }
            else if (a == b && b == c && a == c)
            {
                Console.WriteLine("Trójkąt jest równoboczny");
            }
        }
        else
        {
            Console.WriteLine($"Niestety, z odcinków o długościach {a} cm , {b} cm oraz {c} cm nie da się zbudować trójkąta");
        }
    }
}
