using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // 1. Crear un conjunto de 500 ciudadanos
        HashSet<string> ciudadanos = new HashSet<string>();
        for (int i = 1; i <= 500; i++)
        {
            ciudadanos.Add($"Ciudadano{i}");
        }

        // 2. Crear un conjunto de 75 ciudadanos vacunados con Pfizer
        HashSet<string> vacunadosPfizer = new HashSet<string>();
        Random rnd = new Random();
        while (vacunadosPfizer.Count < 75)
        {
            int index = rnd.Next(1, 501);
            vacunadosPfizer.Add($"Ciudadano{index}");
        }

        // 3. Crear un conjunto de 75 ciudadanos vacunados con AstraZeneca
        HashSet<string> vacunadosAstraZeneca = new HashSet<string>();
        while (vacunadosAstraZeneca.Count < 75)
        {
            int index = rnd.Next(1, 501);
            vacunadosAstraZeneca.Add($"Ciudadano{index}");
        }

        // 4. Ciudadanos que han recibido ambas dosis
        HashSet<string> ambasDosis = new HashSet<string>(vacunadosPfizer.Intersect(vacunadosAstraZeneca));

        // 5. Ciudadanos que solo han recibido Pfizer
        HashSet<string> soloPfizer = new HashSet<string>(vacunadosPfizer.Except(vacunadosAstraZeneca));

        // 6. Ciudadanos que solo han recibido AstraZeneca
        HashSet<string> soloAstraZeneca = new HashSet<string>(vacunadosAstraZeneca.Except(vacunadosPfizer));

        // 7. Ciudadanos que no se han vacunado
        HashSet<string> noVacunados = new HashSet<string>(ciudadanos.Except(vacunadosPfizer.Union(vacunadosAstraZeneca)));

        // Mostrar resultados
        Console.WriteLine("Campaña de Vacunación COVID-19");
        Console.WriteLine($"Total ciudadanos: {ciudadanos.Count}");
        Console.WriteLine($"Vacunados con Pfizer: {vacunadosPfizer.Count}");
        Console.WriteLine($"Vacunados con AstraZeneca: {vacunadosAstraZeneca.Count}");
        Console.WriteLine($"No vacunados: {noVacunados.Count}");
        Console.WriteLine($"Ambas dosis: {ambasDosis.Count}");
        Console.WriteLine($"Solo Pfizer: {soloPfizer.Count}");
        Console.WriteLine($"Solo AstraZeneca: {soloAstraZeneca.Count}");

        void MostrarListado(HashSet<string> listado, string titulo)
        {
            Console.WriteLine($"\n{titulo}:");
            int i = 1;
            foreach (var ciudadano in listado.OrderBy(x => x))
            {
                Console.WriteLine($"{i}. {ciudadano}");
                i++;
            }
        }

        // Mostrar los listados
        MostrarListado(noVacunados, "Ciudadanos que no se han vacunado");
        MostrarListado(ambasDosis, "Ciudadanos que han recibido ambas dosis");
        MostrarListado(soloPfizer, "Ciudadanos que solo han recibido Pfizer");
        MostrarListado(soloAstraZeneca, "Ciudadanos que solo han recibido AstraZeneca");
    }
}
