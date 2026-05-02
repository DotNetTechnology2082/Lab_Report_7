using System;

class StudentData
{
    static void Main()
    {
        string name;
        int vowelCount = 0, consonantCount = 0;

        Console.Write("Enter full name: ");
        name = Console.ReadLine();

        Console.WriteLine("\nCharacters in the name:");

        foreach (char ch in name)
        {
            Console.WriteLine(ch);

            // Check only letters
            if (char.IsLetter(ch))
            {
                char c = char.ToLower(ch);

                if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u')
                    vowelCount++;
                else
                    consonantCount++;
            }
        }

        Console.WriteLine("\nVowels: " + vowelCount);
        Console.WriteLine("Consonants: " + consonantCount);

        // Array part
        int n;
        Console.Write("\nEnter number of subjects: ");
        n = Convert.ToInt32(Console.ReadLine());

        int[] marks = new int[n];
        int sum = 0;

        for (int i = 0; i < n; i++)
        {
            Console.Write("Enter marks for subject " + (i + 1) + ": ");
            marks[i] = Convert.ToInt32(Console.ReadLine());
            sum += marks[i];
        }

        double average = sum / (double)n;

        Console.WriteLine("\nAverage Marks = " + average);
    }
}
