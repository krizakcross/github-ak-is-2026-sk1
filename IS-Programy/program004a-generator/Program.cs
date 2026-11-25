string again = "a";
// Řídicí cyklus aplikace:
// .ToLower() převede vstup na malá písmena, takže program pokračuje při zadání 'a' i 'A'.
// Jakýkoliv jiný vstup program ukončí.
while (again.ToLower() == "a")
{
    Console.Clear();
    Console.WriteLine("****************************");
    Console.WriteLine("***** Generátor čísel *****");
    Console.WriteLine("****************************");
    Console.WriteLine("******* krizakcross ********");
    Console.WriteLine("****************************");
    Console.WriteLine();

    // Počet generovaných čísel větší než nula
    Console.Write("Zadejte počet generovaných čísel (kladné číslo) ");
    int n;
    while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
    {
        Console.Write("Nezadali jste kladné číslo. Zadejte první číslo znovu: ");
    }

    // Načtení dolní meze
    Console.Write("Zadejte dolní mez (kladné číslo): ");
    int lowerBound;
    while (!int.TryParse(Console.ReadLine(), out lowerBound))
    {
        Console.Write("Nezadali jste kladné číslo. Zadejte poslední číslo znovu: ");
    }

    // Načtení horní meze
    Console.Write("Zadejte horní mez (kladné číslo větší nebo rovno dolní meze): ");
    int upperBound;
    while (!int.TryParse(Console.ReadLine(), out upperBound) || upperBound < lowerBound)
    {
        Console.Write("Horní mez musí být kladné číslo větší nebo rovno dolní Zadejte poslední číslo znovu: ");
    }

    // Rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine("===================================================================");
    Console.WriteLine($"Počet čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound} ");
    Console.WriteLine("===================================================================");
    Console.WriteLine();

    //Algoritmus
    // Deklarace alokace pole v pamětí
    int[] myRandNumbs = new int[n];

    // Inicializace generátoru nahodných čísel
    Random myRandNumb = new Random();
    // Random myRandNumb = new Random(50);

    int positive = 0;
    int negative = 0;
    int zero = 0;
    int even = 0;
    int odd = 0;

    // Generování náhodných čísel a jejich uložení do pole
    Console.WriteLine("Vygenerovaná pseudonáhodná čísla: ");
    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound + 1);
        Console.Write($"{myRandNumbs[i]}; ");

        // záporná kladná nuly
        if (myRandNumbs[i] < 0)
            negative++;
        else if (myRandNumbs[i] > 0)
            positive++;
        else
            zero++;
        // sudá nebo lichá
        if (myRandNumbs[i] % 2 == 0)
            even++;
        else
            odd++;


    }

      Console.WriteLine();
    Console.WriteLine("=================================");
    Console.WriteLine($"Počet záporných čísel: {negative}");
    Console.WriteLine($"Počet kladných čísel: {positive}");
    Console.WriteLine($"Počet nul: {zero}");
    Console.WriteLine($"Počet lichých: {odd}");
    Console.WriteLine($"Počet sudých: {even}");
    Console.WriteLine("================================");

    // Dotaz na opakování
    Console.WriteLine();
    Console.Write("Pro opakování programu stiskněte 'a' a potvrďte klávesou Enter: ");
    again = Console.ReadLine() ?? "";
}