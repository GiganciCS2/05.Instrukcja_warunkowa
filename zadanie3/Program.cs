namespace zadanie3;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("\n=================LISTA ZAKUPÓW\n=================\n");
        Console.WriteLine("Wybierz przepis, podając numer: \n [1] - Naleśniki z dżemem \n [2] - Jajecznica \n [3] Tosty \n [4] Spaghetti \n [0] Koniec programu \n\n");
        Console.WriteLine("Twój wybór: ");
        int przepis = int.TryParse(Console.ReadLine(), out int p) ? p : 404;

        if (przepis == 0)
        {
            Environment.Exit(0);
        }
        else if (przepis == 404 || przepis > 4 || przepis < 0)
        {
            Console.WriteLine("ERROR: Wybrano niewłaściwą opcję! Dozwolone tylko wartości całkowite z przedziału 0-4");
            return;
        }

        if (przepis == 1)
        {
            const int DZEM = 1;
            const int JAJA = 2;
            const int OLEJ = 20;
            const int MLEKO = 250;

            string listaZakupow = "";
            bool wybor;

            Console.WriteLine($"Czy masz w domu {DZEM} słoik dżemu? (tak = true; nie = false)");
            wybor = bool.TryParse(Console.ReadLine(), out bool wyb) ? wyb : false;
            if (!wybor) listaZakupow += "- 1 słoik dżemu\n";

            Console.WriteLine($"Czy masz w domu {JAJA} jajka? (tak = wpisz true; nie = wpisz false)");
            wybor = bool.TryParse(Console.ReadLine(), out wyb) ? wyb : false;
            if (!wybor) listaZakupow += "- 2 sztuki jaj\n";

            Console.WriteLine($"Czy masz w domu {OLEJ} ml oleju? (tak = true; nie = false)");
            wybor = bool.TryParse(Console.ReadLine(), out wyb) ? wyb : false;
            if (!wybor) listaZakupow += "- 200 ml oleju\n";

            Console.WriteLine($"Czy masz w domu {MLEKO} ml mleka? (tak = true; nie = false)");
            wybor = bool.TryParse(Console.ReadLine(), out wyb) ? wyb : false;
            if (!wybor) listaZakupow += "- 250 ml oleju\n";

            if (listaZakupow == "")
            {
                Console.WriteLine("Posiadasz w domu wszystkie niezbędne produkty do zrobienia naleśników!");
            }
            else
            {
                Console.WriteLine($"\nNiektórych składników jeszcze brakuje! Musisz kupić jeszcze: \n {listaZakupow}");
            }
        }
        else if (przepis == 2)
        {
            const int CEBULA = 1;
            const int JAJA = 4;
            const int OLEJ = 20;
            const int SZYNKA = 100;

            string listaZakupow = "";
            bool wybor;

            Console.WriteLine($"Czy masz w domu {CEBULA} cebulę? (tak = true; nie = false)");
            wybor = bool.TryParse(Console.ReadLine(), out bool wyb) ? wyb : false;
            if (!wybor) listaZakupow += "- 1 sztuka cebuli\n";

            Console.WriteLine($"Czy masz w domu {JAJA} jajka? (tak = wpisz true; nie = wpisz false)");
            wybor = bool.TryParse(Console.ReadLine(), out wyb) ? wyb : false;
            if (!wybor) listaZakupow += "- 4 sztuki jaj\n";

            Console.WriteLine($"Czy masz w domu {OLEJ} ml oleju? (tak = true; nie = false)");
            wybor = bool.TryParse(Console.ReadLine(), out wyb) ? wyb : false;
            if (!wybor) listaZakupow += "- 20 ml oleju\n";

            Console.WriteLine($"Czy masz w domu {SZYNKA} g szynki? (tak = true; nie = false)");
            wybor = bool.TryParse(Console.ReadLine(), out wyb) ? wyb : false;
            if (!wybor) listaZakupow += "- 100 gramów szynki\n";

            if (listaZakupow == "")
            {
                Console.WriteLine("Posiadasz w domu wszystkie niezbędne produkty do zrobienia jajecznicy!");
            }
            else
            {
                Console.WriteLine($"\nNiektórych składników jeszcze brakuje! Musisz kupić jeszcze: \n {listaZakupow}");
            }
        }
        else if (przepis == 3)
        {
            const int CHLEB = 1;
            const int SER = 1;
            const int MASLO = 100;
            const int KETCHUP = 50;

            string listaZakupow = "";
            bool wybor;

            Console.WriteLine($"Czy masz w domu {CHLEB} chleb tostowy? (tak = true; nie = false)");
            wybor = bool.TryParse(Console.ReadLine(), out bool wyb) ? wyb : false;
            if (!wybor) listaZakupow += "- 1 bochenek chleba tostowego\n";

            Console.WriteLine($"Czy masz w domu {SER} opakowanie sera? (tak = wpisz true; nie = wpisz false)");
            wybor = bool.TryParse(Console.ReadLine(), out wyb) ? wyb : false;
            if (!wybor) listaZakupow += "- 1 opakowanie sera\n";

            Console.WriteLine($"Czy masz w domu {MASLO} g masła? (tak = true; nie = false)");
            wybor = bool.TryParse(Console.ReadLine(), out wyb) ? wyb : false;
            if (!wybor) listaZakupow += "- 100 gramów masła\n";

            Console.WriteLine($"Czy masz w domu {KETCHUP} g ketchupu? (tak = true; nie = false)");
            wybor = bool.TryParse(Console.ReadLine(), out wyb) ? wyb : false;
            if (!wybor) listaZakupow += "- 50 gramów ketchupu\n";

            if (listaZakupow == "")
            {
                Console.WriteLine("Posiadasz w domu wszystkie niezbędne produkty do zrobienia tostów!");
            }
            else
            {
                Console.WriteLine($"\nNiektórych składników jeszcze brakuje! Musisz kupić jeszcze: \n {listaZakupow}");
            }
        }
        else if (przepis == 4)
        {
            const int SOS = 1;
            const int SER = 1;
            const int MAKARON = 500;
            const int MIESO = 200;

            string listaZakupow = "";
            bool wybor;

            Console.WriteLine($"Czy masz w domu {SOS} słoik sosu? (tak = true; nie = false)");
            wybor = bool.TryParse(Console.ReadLine(), out bool wyb) ? wyb : false;
            if (!wybor) listaZakupow += "- 1 słoik sosu\n";

            Console.WriteLine($"Czy masz w domu {SER} opakowanie startego sera? (tak = wpisz true; nie = wpisz false)");
            wybor = bool.TryParse(Console.ReadLine(), out wyb) ? wyb : false;
            if (!wybor) listaZakupow += "- 1 opakowanie startego sera\n";

            Console.WriteLine($"Czy masz w domu {MAKARON} g makaronu? (tak = true; nie = false)");
            wybor = bool.TryParse(Console.ReadLine(), out wyb) ? wyb : false;
            if (!wybor) listaZakupow += "- 500 gramów makaronu\n";

            Console.WriteLine($"Czy masz w domu {MIESO} g mieśa mielonego? (tak = true; nie = false)");
            wybor = bool.TryParse(Console.ReadLine(), out wyb) ? wyb : false;
            if (!wybor) listaZakupow += "- 200 gramów mięsa mielonego\n";

            if (listaZakupow == "")
            {
                Console.WriteLine("Posiadasz w domu wszystkie niezbędne produkty do zrobienia spaghetti!");
            }
            else
            {
                Console.WriteLine($"\nNiektórych składników jeszcze brakuje! Musisz kupić jeszcze: \n {listaZakupow}");
            }
        }
        else
        {
            Console.WriteLine("ERROR: Wybrano niewłaściwą opcję! Dozwolone tylko wartości całkowite z przedziału 0-4");
            return;
        }
    }
}
