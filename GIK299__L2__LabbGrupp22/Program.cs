using System;
using System.Collections.Generic;

// Varje element i arrayen innehåller en dag och en temperatur.
// Fasta temperaturer gör att vi kan testa programmet med samma värden varje gång.
(string Dag, int Temp)[] temperaturerna =
{
    ("1 Maj", 27), ("2 Maj", 24), ("3 Maj", 20), ("4 Maj", 21),
    ("5 Maj", 19), ("6 Maj", 20), ("7 Maj", 21), ("8 Maj", 22),
    ("9 Maj", 23), ("10 Maj", 24), ("11 Maj", 25), ("12 Maj", 26),
    ("13 Maj", 27), ("14 Maj", 28), ("15 Maj", 29), ("16 Maj", 30),
    ("17 Maj", 31), ("18 Maj", 24), ("19 Maj", 26), ("20 Maj", 25),
    ("21 Maj", 25), ("22 Maj", 22), ("23 Maj", 23), ("24 Maj", 26),
    ("25 Maj", 27), ("26 Maj", 20), ("27 Maj", 25), ("28 Maj", 21),
    ("29 Maj", 23), ("30 Maj", 23), ("31 Maj", 19)
};

// Skapar ett objekt av vår klass och skickar in temperaturdatan.
TemperaturStatistik statistik = new TemperaturStatistik(temperaturerna);

// Visar huvudmenyn igen efter varje avslutad funktion.
while (true)
{
    Console.WriteLine("User story 1: få en lista över temperaturdata för varje dag i maj.");
    Console.WriteLine("User story 2: få medeltemperaturen för maj, för en överblick över månadens genomsnitt.");
    Console.WriteLine("User story 3: hitta den dag i maj som hade den högsta temperaturen, och veta vilken temperaturen var.");
    Console.WriteLine("User story 4: hitta den dag i maj som hade den lägsta temperaturen, och veta vilken temperaturen var.");
    Console.WriteLine("User story 5: få mediantemperaturen för maj, för att förstå temperaturfördelningen.");
    Console.WriteLine("User story 6: sortera temperaturerna i stigande eller fallande ordning.");
    Console.WriteLine("User story 7: filtrera temperaturdata så att bara de dagar (dvs. datum) då temperaturen överstiger ett angivet tröskelvärde visas.");
    Console.WriteLine("User story 8: mata in en dag i maj och få dagens temperatur samt temperaturen dagen före och dagen efter.");
    Console.WriteLine("User story 9: få den vanligast förekommande temperaturen i maj.");

    Console.Write("Välj ett alternativ mellan 1-9: ");

    string input = Console.ReadLine();

    // Kör olika delar av programmet beroende på valet.
    switch (input)
    {
        case "1":
            statistik.VisaAlla();
            break;

        case "2":
            double medel = statistik.BeraknaMedel();
            Console.WriteLine($"Medeltemperaturen i maj var {medel:F0} grader.");
            break;

        case "3":
            var max = statistik.HamtaMax();

            foreach (var dag in max)
            {
                Console.WriteLine($"Den högsta temperaturen var {dag.Temp} grader den {dag.Dag}.");
            }

            break;

        case "4":
            var min = statistik.HamtaMin();

            foreach (var dag in min)
            {
                Console.WriteLine($"Den lägsta temperaturen var {dag.Temp} grader den {dag.Dag}.");
            }

            break;

        case "5":
            double median = statistik.BeraknaMedian();
            Console.WriteLine($"Mediantemperaturen i maj var {median} grader.");
            break;

        case "6":
            // Användaren väljer i vilken ordning temperaturerna ska visas.
            Console.WriteLine("1. Stigande ordning (lägst till högst)");
            Console.WriteLine("2. Fallande ordning (högst till lägst)");
            Console.Write("Välj 1 eller 2: ");
            string sorteringsVal = Console.ReadLine();

            if (sorteringsVal == "1" || sorteringsVal == "2")
            {
                statistik.SorteraTemperaturer(sorteringsVal == "1");
            }
            else
            {
                Console.WriteLine("Ogiltigt val.");
            }

            break;

        case "7":
            Console.Write("Ange ett tröskelvärde: ");

            // Kontrollerar att användaren skrev ett heltal.
            if (int.TryParse(Console.ReadLine(), out int threshold))
            {
                statistik.FiltreraTemperaturer(threshold);
            }
            else
            {
                Console.WriteLine("Ogiltigt tröskelvärde.");
            }

            break;

        case "8":
            // Frågar igen tills användaren skriver en giltig dag.
            while (true)
            {
                Console.Write("Ange en dag i maj (1-31): ");

                if (int.TryParse(Console.ReadLine(), out int dagIndex) &&
                    dagIndex >= 1 && dagIndex <= temperaturerna.Length)
                {
                    // Arrayens index börjar på 0, därför drar vi av 1.
                    statistik.VisaTemperaturForDag(dagIndex - 1);
                    break;
                }

                Console.WriteLine("Ogiltig dag. Försök igen med ett tal mellan 1 och 31.");
            }
            break;

        case "9":
            List<int> vanligaste = statistik.FinnVanligast();

            // En tom lista betyder att ingen temperatur förekommer flera gånger.
            if (vanligaste.Count == 0)
            {
                Console.WriteLine("Ingen temperatur förekommer mer än en gång.");
            }
            else
            {
                foreach (int temp in vanligaste)
                {
                    Console.WriteLine($"Vanligast förekommande temperatur: {temp} grader.");
                }
            }

            break;
    }
}
