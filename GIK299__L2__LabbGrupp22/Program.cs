using System;
using System.Collections.Generic;

// Data över dagarnas temperaturer i maj
(string Dag, int Temp)[] temperaturerna =
{
    ("1 Maj", 27), ("2 Maj", 24), ("3 Maj", 20), ("4 Maj", 21),
    ("5 Maj", 19), ("6 Maj", 20), ("7 Maj", 21), ("8 Maj", 22),
    ("9 Maj", 23), ("10 Maj", 24), ("11 Maj", 25), ("12 Maj", 26),
    ("13 Maj", 27), ("14 Maj", 28), ("15 Maj", 29), ("16 Maj", 30),
    ("17 Maj", 31), ("18 Maj", 24), ("19 Maj", 26), ("20 Maj", 25),
    ("21 Maj", 25), ("22 Maj", 22), ("23 Maj", 23), ("24 Maj", 26),
    ("25 Maj", 27), ("26 Maj", 20), ("27 Maj", 25), ("28 Maj", 21),
    ("29 Maj", 23), ("30 Maj", 23), ("31 Maj", 20)
};

// Skapar ett objekt av vår klass
TemperaturStatistik statistik = new TemperaturStatistik();

// Huvudmeny
while (true)
{
    Console.WriteLine("User story 1: få en lista över temperaturdata för varje dag i maj.");
    Console.WriteLine("User story 2: få medeltemperaturen för maj, för en överblick över månadens genomsnitt.");
    Console.WriteLine("User story 3: hitta den dag i maj som hade den högsta temperaturen, och veta vilken temperaturen var.");
    Console.WriteLine("User story 4: hitta den dag i maj som hade den lägsta temperaturen, och veta vilken temperaturen var.");
    Console.WriteLine("User story 5: få mediantemperaturen för maj, för att förstå temperaturfördelningen.");
    Console.WriteLine("User story 7: filtrera temperaturdata så att bara de dagar (dvs. datum) då temperaturen överstiger ett angivet tröskelvärde visas.");
    Console.WriteLine("User story 8: mata in en dag i maj och få dagens temperatur samt temperaturen dagen före och dagen efter.");
    Console.WriteLine("User story 9: få den vanligast förekommande temperaturen i maj.");

    Console.Write("Välj ett alternativ mellan 1-9: ");

    string input = Console.ReadLine();

    switch (input)
    {
        case "1":
            statistik.VisaAlla(temperaturerna);
            break;

        case "2":
            double medel = statistik.BeraknaMedel(temperaturerna);
            Console.WriteLine($"Medeltemperaturen i maj var {medel:F0} grader.");
            break;

        case "3":
            var max = statistik.HamtaMax(temperaturerna);
            Console.WriteLine($"Den högsta temperaturen var {max.Temp} grader den {max.Dag}.");
            break;

        case "4":
            var min = statistik.HamtaMin(temperaturerna);
            Console.WriteLine($"Den lägsta temperaturen var {min.Temp} grader den {min.Dag}.");
            break;

        case "5":
            double median = statistik.BeraknaMedian(temperaturerna);
            Console.WriteLine($"Mediantemperaturen i maj var {median} grader.");
            break;

        case "7":
            Console.Write("Ange ett tröskelvärde: ");

            if (int.TryParse(Console.ReadLine(), out int threshold))
            {
                statistik.FiltreraTemperaturer(temperaturerna, threshold);
            }
            else
            {
                Console.WriteLine("Ogiltigt tröskelvärde.");
            }

            break;

            case "8":
            Console.Write("Ange en dag i maj (1-31): ");
            if (int.TryParse(Console.ReadLine(), out int dagIndex))
            {
                statistik.VisaTemperaturForDag(temperaturerna, dagIndex - 1);
            }
            else
            {
                Console.WriteLine("Ogiltigt dagindex.");
            }
            break;

            case "9":
            int vanligast = statistik.FinnVanligast(temperaturerna);
            Console.WriteLine($"Den vanligast förekommande temperaturen i maj var {vanligast} grader.");
            break;
    }
}