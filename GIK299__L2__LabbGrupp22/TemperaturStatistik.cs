using System;
using System.Collections.Generic;

public class TemperaturStatistik
{
    // User story 1
    public void VisaAlla((string Dag, int Temp)[] temperaturerna)
    {
        Console.WriteLine("Temperaturer för alla dagar i maj:");

        foreach (var dag in temperaturerna)
        {
            Console.WriteLine($"{dag.Dag}: {dag.Temp} grader");
        }
    }

    // User story 2
    public double BeraknaMedel((string Dag, int Temp)[] temperaturerna)
    {
        int summa = 0;

        foreach (var dag in temperaturerna)
        {
            summa += dag.Temp;
        }

        return (double)summa / temperaturerna.Length;
    }

    // User story 3
    public (string Dag, int Temp) HamtaMax((string Dag, int Temp)[] temperaturerna)
    {
        int maxTemp = int.MinValue;
        string maxDag = "";

        foreach (var dag in temperaturerna)
        {
            if (dag.Temp > maxTemp)
            {
                maxTemp = dag.Temp;
                maxDag = dag.Dag;
            }
        }

        return (maxDag, maxTemp);
    }

    // User story 4
    public (string Dag, int Temp) HamtaMin((string Dag, int Temp)[] temperaturerna)
    {
        int minTemp = int.MaxValue;
        string minDag = "";

        foreach (var dag in temperaturerna)
        {
            if (dag.Temp < minTemp)
            {
                minTemp = dag.Temp;
                minDag = dag.Dag;
            }
        }

        return (minDag, minTemp);
    }

    // User story 5
    public double BeraknaMedian((string Dag, int Temp)[] temperaturerna)
    {
        List<int> sorterad = new List<int>();

        foreach (var dag in temperaturerna)
        {
            sorterad.Add(dag.Temp);
        }

        sorterad.Sort();

        int mitten = sorterad.Count / 2;

        if (sorterad.Count % 2 == 0)
        {
            return (sorterad[mitten - 1] + sorterad[mitten]) / 2.0;
        }

        return sorterad[mitten];
    }
    // User story 7
    public void FiltreraTemperaturer((string Dag, int Temp)[] temperaturerna, int threshold)
    {
        Console.WriteLine($"Dagar med temperatur över {threshold} grader:");

        foreach (var dag in temperaturerna)
        {
            if (dag.Temp > threshold)
            {
                Console.WriteLine($"{dag.Dag}: {dag.Temp} grader");
            }
        }
    }
    // User story 8
    public void VisaTemperaturForDag((string Dag, int Temp)[] temperaturerna, int dagIndex)
    {
        if (dagIndex >= 0 && dagIndex < temperaturerna.Length)
        {
            var dag = temperaturerna[dagIndex];
            Console.WriteLine($"{dag.Dag}: {dag.Temp} grader");

            if (dagIndex - 1 >= 0 && dagIndex - 1 < temperaturerna.Length)
            {
                var dagFore = temperaturerna[dagIndex - 1];
                Console.WriteLine($"Dagen före: {dagFore.Dag}: {dagFore.Temp} grader");
            }

            if (dagIndex + 1 >= 0 && dagIndex + 1 < temperaturerna.Length)
            {
                var dagEfter = temperaturerna[dagIndex + 1];
                Console.WriteLine($"Dagen efter: {dagEfter.Dag}: {dagEfter.Temp} grader");
            }
        }

        else
        {
            Console.WriteLine("Ogiltigt dagindex.");
        }
    }

    // User story 9
    public int FinnVanligast((string Dag, int Temp)[] temperaturerna)
        {
            Dictionary<int, int> frekvens = new Dictionary<int, int>();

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

            return frekvens.Aggregate((x, y) => x.Value > y.Value ? x : y).Key;
        }
}