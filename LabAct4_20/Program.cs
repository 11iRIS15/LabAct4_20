using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int[] counts = new int[5]; // A, B, C, D, F
        List<int> scores = new List<int>();

        for (int i = 0; i < 10; i++)
        {
            Console.Write("Enter grade (0-100): ");
            int score = int.Parse(Console.ReadLine());
            scores.Add(score);

            string grade;
            if (score >= 90) grade = "A";
            else if (score >= 80) grade = "B";
            else if (score >= 70) grade = "C";
            else if (score >= 60) grade = "D";
            else grade = "F";

            switch (grade)
            {
                case "A": counts[0]++; break;
                case "B": counts[1]++; break;
                case "C": counts[2]++; break;
                case "D": counts[3]++; break;
                case "F": counts[4]++; break;
            }
        }

        Console.WriteLine("\nGrades entered: " + string.Join(", ", scores));
        Console.WriteLine("A: " + counts[0]);
        Console.WriteLine("B: " + counts[1]);
        Console.WriteLine("C: " + counts[2]);
        Console.WriteLine("D: " + counts[3]);
        Console.WriteLine("F: " + counts[4]);
    }
}
