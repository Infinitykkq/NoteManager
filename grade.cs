using System;
using System.Collections.Generic;
using System.Linq;

class GradeManager
{

    static void Main()
    {

        Console.WriteLine("Anzahl der Schüler eingeben:");
        string numStr = Console.ReadLine();

        int numInt = int.Parse(numStr);


        List<int> grade = new List<int>();


        for (int i = 0; i < numInt; i++)
        {
            Console.WriteLine($"Geben Sie die Noten der Schüler ein. {i + 1}:");

            string gradeStr = Console.ReadLine();

            int gradeInt = int.Parse(gradeStr);

            if (gradeInt < 1 || gradeInt > 100)
            {
                Console.WriteLine("Fehler!");
                i--;
                continue;
            }


            grade.Add(gradeInt);

        }

        int sum = 0;

        foreach (int n in grade)
        {
            sum += n;

        }
        double avarage = (double)sum / grade.Count;

        Console.WriteLine($"Min: {grade.Min()}");
        Console.WriteLine($"Durchschnitt: {avarage}");
        Console.WriteLine($"Max: {grade.Max()}");
    }

}
