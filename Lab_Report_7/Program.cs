using System;

class StringArrayExample
{
    static void Main()
    {
        string name;
        int vowels = 0, consonants = 0;

        // Input name
        Console.Write("Enter student's full name: ");
        name = Console.ReadLine().ToLower();

        Console.WriteLine("\nCharacters in the name:");

        // Display each character
        foreach (char ch in name)
        {
            Console.WriteLine(ch);

            // Check vowels and consonants
            if (char.IsLetter(ch))
            {
                if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u')
                    vowels++;
                else
                    consonants++;
            }
        }

        Console.WriteLine("\nVowels: " + vowels);
        Console.WriteLine("Consonants: " + consonants);

        // Array for marks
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

        Console.WriteLine("\nTotal Marks = " + total);
        Console.WriteLine("Average Marks = " + average);
    }
}