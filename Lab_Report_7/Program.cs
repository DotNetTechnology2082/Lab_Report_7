using System;

class StudentInfo
{
    static void Main()
    {
        // Accept student's full name
        Console.Write("Enter student's full name: ");
        string name = Console.ReadLine();

        int vowels = 0, consonants = 0;

        Console.WriteLine("\nCharacters in the name:");

        // Display each character using iteration
        foreach (char ch in name)
        {
            Console.WriteLine(ch);

            // Check vowels and consonants
            if (char.IsLetter(ch))
            {
                char lower = char.ToLower(ch);

                if (lower == 'a' || lower == 'e' || lower == 'i' || lower == 'o' || lower == 'u')
                    vowels++;
                else
                    consonants++;
            }
        }

        Console.WriteLine("\nNumber of vowels: " + vowels);
        Console.WriteLine("Number of consonants: " + consonants);

        // Array for storing marks
        Console.Write("\nEnter number of subjects: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int[] marks = new int[n];
        int total = 0;

        // Input marks
        for (int i = 0; i < n; i++)
        {
            Console.Write("Enter marks for subject " + (i + 1) + ": ");
            marks[i] = Convert.ToInt32(Console.ReadLine());
            total += marks[i];
        }

        // Calculate average
        double average = total / (double)n;

        Console.WriteLine("\nAverage marks: " + average);
    }
}