namespace rozgrzewka;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Podaj oceny z matematyki, fizyki oraz informatyki (oddzielone enterem)");
        int gradeMath = int.TryParse(Console.ReadLine(), out int math) ? math : 0;
        int gradePhysics = int.TryParse(Console.ReadLine(), out int physics) ? physics : 0;
        int gradeIT = int.TryParse(Console.ReadLine(), out int it) ? it : 0;

        Console.WriteLine("Podaj procentową frekwencję na zajęciach:");
        float attendance = float.TryParse(Console.ReadLine(), out float atten) ? atten : 0f;
        float avg = (float)(gradeMath + gradePhysics + gradeIT) / 3;

        bool ifScholarship = (avg >= 4.75 && attendance >= 85);
        string result = ifScholarship ? "Tak, gratulacje!" : "Nie, postaraj się i spróbuj następnym razem!";

        Console.WriteLine($"Czy dostaniesz stypendium? (Średnia: {Math.Round(avg, 2)}; Frekwencja: {atten}%) {result}");
        Console.ReadKey();
    }
}
