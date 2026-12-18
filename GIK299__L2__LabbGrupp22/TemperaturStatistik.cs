using System;
using System.Collections.Generic;

public class TemperaturStatistik
{
    // Sparar arrayen så att alla metoder kan använda samma temperaturdata.
    private (string Dag, int Temp)[] temperaturerna;

    // Tar emot temperaturdatan när objektet skapas.
    public TemperaturStatistik((string Dag, int Temp)[] data)
    {
        temperaturerna = data;
    }

    // User story 1
    public void VisaAlla()
    {
        Console.WriteLine("Temperaturer för alla dagar i maj:");

        // Går igenom arrayen och skriver ut varje dag och temperatur.
        foreach (var dag in temperaturerna)
        {
            Console.WriteLine($"{dag.Dag}: {dag.Temp} grader");
        }
    }

    // User story 2
    public double BeraknaMedel()
    {
        // Summerar alla temperaturer.
        int summa = 0;

        foreach (var dag in temperaturerna)
        {
            summa += dag.Temp;
        }

        // Delar summan med antalet dagar. Double gör att vi kan få decimaler.
        return (double)summa / temperaturerna.Length;
    }

    // User story 3
    public List<(string Dag, int Temp)> HamtaMax()
    {
        int maxTemp = int.MinValue;

        // Hitta den högsta temperaturen
        foreach (var dag in temperaturerna)
        {
            if (dag.Temp > maxTemp)
            {
                maxTemp = dag.Temp;
            }
        }

        List<(string Dag, int Temp)> maxDagar = new List<(string Dag, int Temp)>();

        // Lägg till alla dagar med den högsta temperaturen
        foreach (var dag in temperaturerna)
        {
            if (dag.Temp == maxTemp)
            {
                maxDagar.Add(dag);
            }
        }

        return maxDagar;
    }

    // User story 4
    public List<(string Dag, int Temp)> HamtaMin()
    {
        int minTemp = int.MaxValue;

        // Hitta den lägsta temperaturen
        foreach (var dag in temperaturerna)
        {
            if (dag.Temp < minTemp)
            {
                minTemp = dag.Temp;
            }
        }

        List<(string Dag, int Temp)> minDagar = new List<(string Dag, int Temp)>();

        // Lägg till alla dagar med den lägsta temperaturen
        foreach (var dag in temperaturerna)
        {
            if (dag.Temp == minTemp)
            {
                minDagar.Add(dag);
            }
        }

        return minDagar;
    }

    // User story 5
    public double BeraknaMedian()
    {
        // Använder en separat lista för att inte ändra ordningen i originalarrayen.
        List<int> sorterad = new List<int>();

        foreach (var dag in temperaturerna)
        {
            sorterad.Add(dag.Temp);
        }

        sorterad.Sort();

        int mitten = sorterad.Count / 2;

        // Vid jämnt antal tar vi medelvärdet av de två mittersta temperaturerna.
        if (sorterad.Count % 2 == 0)
        {
            return (sorterad[mitten - 1] + sorterad[mitten]) / 2.0;
        }

        return sorterad[mitten];
    }
    // User story 6
    public void SorteraTemperaturer(bool stigande)
    {
        // Lägger temperaturerna i en ny lista så att originalarrayen inte ändras.
        List<int> sorterade = new List<int>();

        foreach (var dag in temperaturerna)
        {
            sorterade.Add(dag.Temp);
        }

        // Sorterar från lägsta till högsta temperatur.
        sorterade.Sort();

        // Vänder ordningen om användaren valde fallande sortering.
        if (!stigande)
        {
            sorterade.Reverse();
        }

        Console.WriteLine("Sorterade temperaturer:");

        foreach (int temp in sorterade)
        {
            Console.WriteLine($"{temp} grader");
        }
    }

    // User story 7
    public void FiltreraTemperaturer(int threshold)
    {
        Console.WriteLine($"Dagar med temperatur över {threshold} grader:");

        foreach (var dag in temperaturerna)
        {
            // Visar bara dagar som är varmare än det angivna värdet.
            if (dag.Temp > threshold)
            {
                Console.WriteLine($"{dag.Dag}: {dag.Temp} grader");
            }
        }
    }
    // User story 8
    public void VisaTemperaturForDag(int dagIndex)
    {
        // Kollar att dagen finns i arrayen.
        if (dagIndex >= 0 && dagIndex < temperaturerna.Length)
        {
            var dag = temperaturerna[dagIndex];
            Console.WriteLine($"{dag.Dag}: {dag.Temp} grader");

            // Kollar om det finns en dag före.
            if (dagIndex - 1 >= 0 && dagIndex - 1 < temperaturerna.Length)
            {
                var dagFore = temperaturerna[dagIndex - 1];
                Console.WriteLine($"Dagen före: {dagFore.Dag}: {dagFore.Temp} grader");
            }
            else
            {
                Console.WriteLine("Dagen före saknas i temperaturdatan för maj.");
            }

            // Kollar om det finns en dag efter.
            if (dagIndex + 1 >= 0 && dagIndex + 1 < temperaturerna.Length)
            {
                var dagEfter = temperaturerna[dagIndex + 1];
                Console.WriteLine($"Dagen efter: {dagEfter.Dag}: {dagEfter.Temp} grader");
            }
            else
            {
                Console.WriteLine("Dagen efter saknas i temperaturdatan för maj.");
            }
        }
        else
        {
            Console.WriteLine("Ogiltigt dagindex.");
        }
    }

    // User story 9
    public List<int> FinnVanligast()
    {
        // Dictionary kopplar varje temperatur till hur många gånger den förekommer.
        Dictionary<int, int> frekvens = new Dictionary<int, int>();

        // Räkna hur många gånger varje temperatur förekommer
        foreach (var dag in temperaturerna)
        {
            if (frekvens.ContainsKey(dag.Temp))
            {
                frekvens[dag.Temp]++;
            }
            else
            {
                frekvens[dag.Temp] = 1;
            }
        }

        // Hitta det högsta antalet förekomster
        int hogstaFrekvens = 0;

        foreach (var item in frekvens)
        {
            if (item.Value > hogstaFrekvens)
            {
                hogstaFrekvens = item.Value;
            }
        }

        // Samla alla temperaturer med högsta frekvensen
        List<int> vanligaste = new List<int>();

        foreach (var item in frekvens)
        {
            if (item.Value == hogstaFrekvens && hogstaFrekvens > 1)
            {
                vanligaste.Add(item.Key);
            }
        }

        return vanligaste;
    }
}
