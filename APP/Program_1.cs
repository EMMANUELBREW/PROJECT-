using System;
using System.Collections.Generic;

namespace StudentResultsProcessingSystem
{
    // Represents a single student and their course scores
    class Student
    {
        public string Name { get; set; }
        public string Id { get; set; }
        public string Programme { get; set; }
        public string Level { get; set; }
        public int[] Scores { get; set; } = new int[5]; // 5 course scores
    }

    class Program
    {
        // Names of the 5 courses, in required order
        static readonly string[] CourseNames = new string[]
        {
            "Programming with C#",
            "Database Systems",
            "Computer Networks",
            "Web Development",
            "Mathematics for Computing"
        };

        const int NumberOfStudents = 3;

        static List<Student> students = new List<Student>();
        static bool resultsEntered = false;

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("===== STUDENT RESULTS PROCESSING SYSTEM =====");
                Console.WriteLine("1. Enter Student Results");
                Console.WriteLine("2. View Student Report");
                Console.WriteLine("3. Exit");
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        EnterStudentResults();
                        break;
                    case "2":
                        ViewStudentReport();
                        break;
                    case "3":
                        Console.WriteLine("Thank you for using the Student Results Processing System.");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please choose 1, 2, or 3.");
                        Console.WriteLine();
                        break;
                }
            }
        }

        // Collects data for exactly 3 students
        static void EnterStudentResults()
        {
            students = new List<Student>();

            for (int i = 0; i < NumberOfStudents; i++)
            {
                Console.WriteLine($"--- Entering details for Student {i + 1} of {NumberOfStudents} ---");

                Student student = new Student();

                Console.Write("Full Name: ");
                student.Name = Console.ReadLine();

                Console.Write("Student ID: ");
                student.Id = Console.ReadLine();

                Console.Write("Programme: ");
                student.Programme = Console.ReadLine();

                Console.Write("Level: ");
                student.Level = Console.ReadLine();

                // Collect 5 course scores using a loop
                for (int j = 0; j < CourseNames.Length; j++)
                {
                    student.Scores[j] = ReadValidScore(CourseNames[j]);
                }

                students.Add(student);
                Console.WriteLine();
            }

            resultsEntered = true;
            Console.WriteLine("All student results have been entered successfully.");
            Console.WriteLine();
        }

        // Prompts for a score and validates it is between 0 and 100, re-prompting until valid
        static int ReadValidScore(string courseName)
        {
            int score;
            bool isValid = false;

            do
            {
                Console.Write($"{courseName} Score: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out score) && score >= 0 && score <= 100)
                {
                    isValid = true;
                }
                else
                {
                    Console.WriteLine("Invalid score. Score must be between 0 and 100.");
                }
            } while (!isValid);

            return score;
        }

        // Displays the report for each of the 3 students
        static void ViewStudentReport()
        {
            if (!resultsEntered || students.Count == 0)
            {
                Console.WriteLine("No student results found. Please enter student results first (Option 1).");
                Console.WriteLine();
                return;
            }

            foreach (Student student in students)
            {
                int total = CalculateTotal(student);
                double average = CalculateAverage(total);
                string grade = CalculateGrade(average);
                string status = CalculateStatus(average);

                Console.WriteLine("===== STUDENT RESULTS REPORT =====");
                Console.WriteLine();
                Console.WriteLine($"Student Name: {student.Name}");
                Console.WriteLine($"Student ID: {student.Id}");
                Console.WriteLine($"Programme: {student.Programme}");
                Console.WriteLine($"Level: {student.Level}");
                Console.WriteLine();

                for (int j = 0; j < CourseNames.Length; j++)
                {
                    Console.WriteLine($"{CourseNames[j]}: {student.Scores[j]}");
                }

                Console.WriteLine();
                Console.WriteLine($"Total Score: {total}");
                Console.WriteLine($"Average Score: {average:F1}");
                Console.WriteLine($"Grade: {grade}");
                Console.WriteLine($"Status: {status}");
                Console.WriteLine();
            }

            // Optional enhancements: best/lowest student and class average
            DisplayClassSummary();
        }

        // Calculates the total score for a student
        static int CalculateTotal(Student student)
        {
            int total = 0;
            for (int j = 0; j < student.Scores.Length; j++)
            {
                total += student.Scores[j];
            }
            return total;
        }

        // Calculates the average score from the total
        static double CalculateAverage(int total)
        {
            return (double)total / 5;
        }

        // Determines the letter grade based on average
        static string CalculateGrade(double average)
        {
            if (average >= 80) return "A";
            if (average >= 70) return "B";
            if (average >= 60) return "C";
            if (average >= 50) return "D";
            return "F";
        }

        // Determines pass/fail status based on average
        static string CalculateStatus(double average)
        {
            return average >= 50 ? "Passed" : "Failed";
        }

        // Optional enhancement: shows best/lowest student and class average
        static void DisplayClassSummary()
        {
            Student best = students[0];
            Student lowest = students[0];
            double bestAvg = CalculateAverage(CalculateTotal(best));
            double lowestAvg = bestAvg;
            double sumOfAverages = 0;

            foreach (Student student in students)
            {
                double avg = CalculateAverage(CalculateTotal(student));
                sumOfAverages += avg;

                if (avg > bestAvg)
                {
                    bestAvg = avg;
                    best = student;
                }

                if (avg < lowestAvg)
                {
                    lowestAvg = avg;
                    lowest = student;
                }
            }

            double classAverage = sumOfAverages / students.Count;

            Console.WriteLine("===== CLASS SUMMARY =====");
            Console.WriteLine($"Best Student: {best.Name} (Average: {bestAvg:F1})");
            Console.WriteLine($"Lowest Student: {lowest.Name} (Average: {lowestAvg:F1})");
            Console.WriteLine($"Class Average: {classAverage:F1}");
            Console.WriteLine();
        }
    }
}
