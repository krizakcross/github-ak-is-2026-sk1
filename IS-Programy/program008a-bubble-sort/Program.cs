using System.Diagnostics;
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

    //Algoritmus
    // Deklarace alokace pole v pamětí
    int[] myRandNumbs = new int[n];

    // Inicializace generátoru nahodných čísel
    Random myRandNumb = new Random();


    // Generování náhodných čísel a jejich uložení do pole
    Console.WriteLine("Vygenerovaná pseudonáhodná čísla: ");
    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound + 1);
        Console.Write($"{myRandNumbs[i]}; ");
    }

    // Seřazení pomocí bubble sortu

    // Proměnné pro analýzu algoritmu
    long numCompare = 0; // Počet porovnání
    long numSwaps = 0; // Počet provedených výměn

    // Stopky pro změření realného času
    Stopwatch Stopky = new Stopwatch();
    Stopky.Start();

    // Vnější cyklus: určuje počet průchodů polem
    for (int i = 0; i < n - 1; i++)
    {
        numCompare++;
        // Vnitřní cyklus
        for (int j = 0; j < n - 1 - i; j++)
        {
            if (myRandNumbs[j] > myRandNumbs[j + 1])
            {
                int tmp = myRandNumbs[j + 1];
                myRandNumbs[j + 1] = myRandNumbs[j];
                myRandNumbs[j] = tmp;
                numSwaps++;
            }
        }

    }
    Stopky.Stop();

    // Výpis seřazeného pole
    Console.WriteLine();
    Console.WriteLine();

    Console.WriteLine("=================================================");
    Console.WriteLine("Seřazená čísla pomocí bubble sort: ");
    Console.WriteLine();

    Console.ForegroundColor = ConsoleColor.White;
    for (int i = 0; i < n; i++)
    {
        Console.Write($"{myRandNumbs[i]}; ");
    }
    Console.ResetColor();
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine($"Počet porovnání = {numCompare} Počet prohození = {numSwaps}");
    Console.WriteLine($"Čas na seřazení = {Stopky.TimeElapsed}");


    // Rekapitulace zadaných hodnot
    Console.WriteLine("===================================================================");
    Console.WriteLine($"Počet čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound} ");
    Console.WriteLine("===================================================================");
    Console.WriteLine();


    // Dotaz na opakování
    Console.WriteLine();
    Console.Write("Pro opakování programu stiskněte 'a' a potvrďte klávesou Enter: ");
    again = Console.ReadLine() ?? "";
}