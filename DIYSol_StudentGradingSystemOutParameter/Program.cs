namespace DIYSol_StudentGradingSystemOutParameter
{
    internal class Program
    {
        // Method: Calculate grade with out parameters
        public static void CalculateGrade(int[] marks, out double avg, out string grade)
        {
            if (marks.Length == 0)
            {
                avg = 0;
                grade = "N/A";
                return;
            }

            double sum = 0;
            foreach (int m in marks)
            {
                sum += m;
            }

            avg = sum / marks.Length;

            if (avg >= 90) grade = "A";
            else if (avg >= 80) grade = "B";
            else if (avg >= 70) grade = "C";
            else if (avg >= 60) grade = "D";
            else grade = "F";
        }

        // Bonus: Flexible version using params keyword
        public static void CalculateGradeWithParams(out double avg, out string grade, params int[] marks)
        {
            CalculateGrade(marks, out avg, out grade);
        }

        static void Main(string[] args)
        {
            Console.Write("Enter number of students: ");
            int stdCount = Convert.ToInt32(Console.ReadLine());

            // Arrays to store results
            string[] names = new string[stdCount];
            double[] averages = new double[stdCount];
            string[] grades = new string[stdCount];

            for (int i = 0; i < stdCount; i++)
            {
                Console.WriteLine($"\n--- Student {i + 1} ---");
                Console.Write("Enter student name: ");
                names[i] = Console.ReadLine();

                Console.Write("Enter number of courses: ");
                int courseCount = Convert.ToInt32(Console.ReadLine());

                int[] marks = new int[courseCount];
                for (int j = 0; j < courseCount; j++)
                {
                    Console.Write($"Enter mark for subject {j + 1}: ");
                    while (!int.TryParse(Console.ReadLine(), out marks[j]) || marks[j] < 0 || marks[j] > 100)
                    {
                        Console.Write("Invalid mark. Please enter a number between 0 and 100: ");
                    }
                }

                // Use our method
                CalculateGrade(marks, out averages[i], out grades[i]);
            }

            // Display summary table
            Console.WriteLine("\n===== Student Summary =====");
            Console.WriteLine($"{"Name",-15} {"Average",-10} {"Grade",-5}");
            Console.WriteLine(new string('-', 35));

            for (int i = 0; i < stdCount; i++)
            {
                Console.WriteLine($"{names[i],-15} {averages[i],-10:F2} {grades[i],-5}");
            }
        }
    }
}
