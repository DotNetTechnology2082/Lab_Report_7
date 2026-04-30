using System;

class StringCharArrayDemo
{
    static void Main()
    {
        // Accept student's full name
        Console.Write("Enter student's full name: ");
        string fullName = Console.ReadLine();

        Console.WriteLine("\nCharacters in the name:");

        int vowels = 0, consonants = 0;

        // Iterate through each character
        foreach (char ch in fullName)
        {
            Console.WriteLine(ch);

            // Check only alphabets
            if (char.IsLetter(ch))
            {
                char lower = char.ToLower(ch);

                // Check vowels
                if (lower == 'a' || lower == 'e' || lower == 'i' || lower == 'o' || lower == 'u')
                {
                    vowels++;
                }
                else
                {
                    consonants++;
                }
            }
        }

        Console.WriteLine("\nNumber of Vowels: " + vowels);
        Console.WriteLine("Number of Consonants: " + consonants);

        // Array for marks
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

        Console.WriteLine("\nAverage Marks = " + average);

        Console.ReadLine();
    }
}
