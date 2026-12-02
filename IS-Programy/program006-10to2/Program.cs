string again = "a";
// Řídicí cyklus aplikace:
// .ToLower() převede vstup na malá písmena, takže program pokračuje při zadání 'a' i 'A'.
// Jakýkoliv jiný vstup program ukončí.
while (again.ToLower() == "a")
{
    Console.Clear();
    Console.WriteLine("****************************");
    Console.WriteLine("***** Generátor max, min *****");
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
    Console.Write("Zadejte dolní mez: ");
    int lowerBound;
    while (!int.TryParse(Console.ReadLine(), out lowerBound))
    {
        Console.Write("Nezadali jste číslo. Zadejte poslední číslo znovu: ");
    }

    // Načtení horní meze
    Console.Write("Zadejte horní mez: ");
    int upperBound;
    while (!int.TryParse(Console.ReadLine(), out upperBound) || upperBound < lowerBound)
    {
        Console.Write("Horní mez musí být číslo větší nebo rovno dolní Zadejte poslední číslo znovu: ");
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
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound+1);
        Console.Write($"{myRandNumbs[i]}; ");
    }

    // Hledání max. min. a jejich pozic
    int max = myRandNumbs[0];
    int min = myRandNumbs[0];
    int posMax = 0;
    int posMin = 0;

    for (int i = 1; i < n; i++)
    {
        if (myRandNumbs[i] > max)
        {
            max = myRandNumbs[i];
            posMax = i;
        }
        if (myRandNumbs[i] < min)
        {
            min = myRandNumbs[i];
            posMin = i;
        }
    }


    // Rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine("====================");
    Console.WriteLine($"Maximum: {max}");
    Console.WriteLine($"Pozice maxima: {posMax + 1}");
    Console.WriteLine("====================");
    Console.WriteLine($"Minimum: {min}");
    Console.WriteLine($"Pozice minima: {posMin + 1}");
    Console.WriteLine("====================");
    Console.WriteLine();

    // Převod maxima do binární soustavy

    // Ošetření speciálních případů

    if (max == 0)
    {
        Console.WriteLine("Binární zápis maxima: 0");
    }
    else if (max < 0)
    {
        Console.WriteLine("Maximum je záporné číslo");
    }
    else
    {
        // Pracovní proměná
        int tempMax = max;

        // Pole pro uložení zbytků
        int[] zbytky = new int[32];

        // Počítadlo kolik bitů (zbytků) jsme získali
        int zbytcount = 0;

        // cyklus - dělení dvěmi dokud podíl neklesne na nulu
        while (tempMax > 0)
        {
            // Určíme zbytek
            zbytky[zbytcount] = tempMax % 2;

            // celočíselné dělení dvěma
            tempMax = tempMax / 2;

            // Zvýšení počtu nalezených zbytků
            zbytcount++;

        }
        // Výpis zbytků v opačném pořadí (zprava doleva)
        Console.Write($"Binární zápis maxima ({max}): ");
        for (int i = zbytcount - 1; i >= 0; i--)
        {
            Console.Write(zbytky[i]);
        }
        Console.WriteLine();
    }

    // Dotaz na opakování
    Console.WriteLine();
    Console.Write("Pro opakování programu stiskněte 'a' a potvrďte klávesou Enter: ");
    again = Console.ReadLine() ?? "";
}