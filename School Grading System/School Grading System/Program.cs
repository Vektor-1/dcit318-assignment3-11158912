using System;
using System.Collections.Generic;
using System.IO;

namespace School_Grading_System
{
    class Program
    {
        static void Main(string[] args)
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string studentFile = Path.Combine(basePath, "students.txt");
            string reportFile = Path.Combine(basePath, "report.txt");

            var processor = new StudentResultProcessor(studentFile);

            try
            { 
                List<Student> students = processor.ReadStudentsFromFile();
                processor.WriteReportToFile(students, reportFile);
                Console.WriteLine("Processing complete!");
            }
            catch (MissingFieldException ex)
            {
                Console.WriteLine($"Missing field error: {ex.Message}");
            }
            catch (InvalidScoreFormatException ex)
            {
                Console.WriteLine($"Invalid score format: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Invalid ID format: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
    }
}
