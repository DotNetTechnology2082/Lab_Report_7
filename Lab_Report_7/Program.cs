using System;
using System.Linq;

namespace Lab_Report_7
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Lab Report 7: Strings, Characters, and Arrays in C# ===\n");

            // ------------------- PART 1: STRING AND CHARACTER MANIPULATION -------------------
            Console.Write("Enter student's full name: ");
            string fullName = Console.ReadLine();

            // 1. Display each character using iteration
            Console.WriteLine("\n1. Displaying each character of the name:");
            for (int i = 0; i < fullName.Length; i++)
            {
                Console.WriteLine($"   Character at index {i}: '{fullName[i]}'");
            }

            // 2. Count vowels and consonants (case-insensitive)
            int vowelCount = 0;
            int consonantCount = 0;
            string vowels = "aeiouAEIOU";

            foreach (char ch in fullName)
            {
                if (char.IsLetter(ch)) // Only count actual letters (skip spaces, digits, punctuation)
                {
                    if (vowels.Contains(ch))
                        vowelCount++;
                    else
                        consonantCount++;
                }
            }

            Console.WriteLine($"\n2. Vowel count: {vowelCount}");
            Console.WriteLine($"   Consonant count: {consonantCount}");

            // ------------------- PART 2: ARRAY AND AVERAGE MARKS -------------------
            Console.Write("\nEnter number of subjects: ");
            int numSubjects;
            while (!int.TryParse(Console.ReadLine(), out numSubjects) || numSubjects <= 0)
            {
                Console.Write("Invalid input. Please enter a positive integer: ");
            }

            double[] marks = new double[numSubjects];
            double sum = 0;

            // Storing marks
            Console.WriteLine($"\nEnter marks for {numSubjects} subjects (out of 100):");
            for (int i = 0; i < numSubjects; i++)
            {
                Console.Write($"Subject {i + 1}: ");
                double mark;
                while (!double.TryParse(Console.ReadLine(), out mark) || mark < 0 || mark > 100)
                {
                    Console.Write("Invalid input. Enter a number between 0 and 100: ");
                }
                marks[i] = mark;
                sum += marks[i];
            }

            // Calculate average
            double average = sum / numSubjects;

            // Display marks stored in array
            Console.WriteLine("\n3. Marks stored in array:");
            for (int i = 0; i < marks.Length; i++)
            {
                Console.WriteLine($"   Subject {i + 1}: {marks[i]}");
            }

            Console.WriteLine($"\n4. Average marks: {average:F2}");

            // Optional: Display grade based on average
            if (average >= 90) Console.WriteLine("   Grade: A+");
            else if (average >= 80) Console.WriteLine("   Grade: A");
            else if (average >= 70) Console.WriteLine("   Grade: B+");
            else if (average >= 60) Console.WriteLine("   Grade: B");
            else if (average >= 50) Console.WriteLine("   Grade: C+");
            else if (average >= 40) Console.WriteLine("   Grade: C");
            else Console.WriteLine("   Grade: F (Fail)");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}

