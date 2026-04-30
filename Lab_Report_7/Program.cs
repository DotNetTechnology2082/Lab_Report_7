using System;

class StringCharArrayDemo
{
    static void Main()
    {
        // Accept student's full name
        Console.Write("Enter student's full name: ");
        string name = Console.ReadLine();

        int vowels = 0, consonants = 0;

        Console.WriteLine("\nCharacters in the name:");

        // Display each character and count vowels/consonants
        foreach (char ch in name)
        {
            Console.WriteLine(ch);

            if (char.IsLetter(ch))
            {
                char lower = char.ToLower(ch);

                if (lower == 'a' || lower == 'e' || lower == 'i' || lower == 'o' || lower == 'u')
                    vowels++;
                else
                    consonants++;
            }
        }

        Console.WriteLine("\nVowels: " + vowels);
        Console.WriteLine("Consonants: " + consonants);

        // Array for storing marks
        Console.Write("\nEnter number of subjects: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int[] marks = new int[n];
        int sum = 0;

        // Input marks
        for (int i = 0; i < n; i++)
        {
            Console.Write("Enter marks for subject " + (i + 1) + ": ");
            marks[i] = Convert.ToInt32(Console.ReadLine());
            sum += marks[i];
        }

        // Calculate average
        double average = (double)sum / n;

        Console.WriteLine("\nAverage Marks: " + average);
    }
}