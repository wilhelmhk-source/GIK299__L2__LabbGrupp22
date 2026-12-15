using System;
using System.Collections.Generic;
using System.Xml;

// Dagarna i Maj
List<string> dagar = new() { "1 Maj", "2 Maj", "3 Maj", "4 Maj", "5 Maj", "6 Maj", "7 Maj", "8 Maj", "9 Maj", "10 Maj", "11 Maj", "12 Maj", "13 Maj", "14 Maj", "15 Maj", "16 Maj", "17 Maj", "18 Maj", "19 Maj", "20 Maj", "21 Maj", "22 Maj", "23 Maj", "24 Maj", "25 Maj", "26 Maj", "27 Maj", "28 Maj", "29 Maj", "30 Maj", "31 Maj"
};

// Temperaturer
List<int> temperaturer = new() { 27, 24, 20, 21, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 24, 26, 25, 25, 22, 23, 26, 27, 20, 25, 21, 23, 23, 20
};

// Data över dagarnas temperaturer i Maj (dictionary)
Dictionary<string, int> temperaturerna = new()
{
    { "1 Maj", 27 },
    { "2 Maj", 24 },
    { "3 Maj", 20 },
    { "4 Maj", 21 },
    { "5 Maj", 19 },
    { "6 Maj", 20 },
    { "7 Maj", 21 },
    { "8 Maj", 22 },
    { "9 Maj", 23 },
    { "10 Maj", 24 },
    { "11 Maj", 25 },
    { "12 Maj", 26 },
    { "13 Maj", 27 },
    { "14 Maj", 28 },
    { "15 Maj", 29 },
    { "16 Maj", 30 },
    { "17 Maj", 31 },
    { "18 Maj", 24 },
    { "19 Maj", 26 },
    { "20 Maj", 25 },
    { "21 Maj", 25 },
    { "22 Maj", 22 },
    { "23 Maj", 23 },
    { "24 Maj", 26 },
    { "25 Maj", 27 },
    { "26 Maj", 20 },
    { "27 Maj", 25 },
    { "28 Maj", 21 },
    { "29 Maj", 23 },
    { "30 Maj", 23 },
    { "31 Maj", 20 }
};

// Huvudmeny, återkom hit efter att kod är slutfört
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
        //------------------------------------------------------------------------------------------------------------
        // Om användaren skriver "alla", printa ut hela dictionary (temperaturerna för varje dag i Maj)
        case "1":
            {
                Console.WriteLine("Temperaturer för alla dagar i Maj:");
                foreach (var dag in temperaturerna)
                {
                    Console.WriteLine($"{dag.Key}: {dag.Value} grader");
                }
                continue; // Gå tillbaka till huvudmeny
            }

            // Ge error meddelande om användarens input finns med här:
            if ((string.IsNullOrWhiteSpace(input) || !dagar.Contains(input)))
            {
                Console.WriteLine("Felaktig dag. Vänligen ange en dag mellan 1 och 31 Maj");
                input = Console.ReadLine();
                continue;
            }

            // Denna printar ut temperaturen i en individuell dag vald I Maj
            if (temperaturerna.TryGetValue(input, out int temperatur))
            {
                Console.WriteLine($"Temperaturen den {input} var {temperatur} grader.");
            }
            break;

        case "2":
            {
                int summa = 0;

                foreach (int temp in temperaturerna.Values)
                {
                    summa += temp;
                }

                Console.WriteLine($"Totala summan är: {summa}");
            }

            break;


        default:
            Console.WriteLine("Ogiltigt alternativ. Vänlingen försök igen.");
            break;


    }
}
//------------------------------------------------------------------------------------------------------------


