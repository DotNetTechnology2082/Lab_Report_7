using System;

class Program
{
    static void Main()
    {
        string name;
        int vowels = 0, consonants = 0;

        // Input full name
        Console.Write("Enter student's full name: ");
        name = Console.ReadLine();

        Console.WriteLine("\nCharacters in the name:");

        // Display each character and count vowels/consonants
        foreach (char ch in name)
        {
            Console.Write(ch + " ");

            if (char.IsLetter(ch))
            {
                char c = char.ToLower(ch);

                if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u')
                    vowels++;
                else
                    consonants++;
            }
        }

        Console.WriteLine("\n\nNumber of Vowels: " + vowels);
        Console.WriteLine("Number of Consonants: " + consonants);

        // Array for marks
        Console.Write("\nEnter number of subjects: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int[] marks = new int[n];  // n number of elements stored in the marks array:)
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
    }
}