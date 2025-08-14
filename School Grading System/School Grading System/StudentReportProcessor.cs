using System;
using System.Collections.Generic;
using System.IO;

namespace School_Grading_System
{
    public class StudentResultProcessor
    {
        private readonly string _inputFilePath;

        public StudentResultProcessor(string inputFilePath)
        {
            _inputFilePath = inputFilePath;
        }

        public List<Student> ReadStudentsFromFile()
        {
            if (!File.Exists(_inputFilePath))
                throw new FileNotFoundException($"The file '{_inputFilePath}' does not exist.");

            List<Student> students = new List<Student>();

            using (StreamReader sr = new StreamReader(_inputFilePath))
            {
                string? line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] parts = line.Split(',');

                    if (parts.Length < 3)
                        throw new MissingFieldException($"Missing field in line: {line}");

                    if (!int.TryParse(parts[0], out int id))
                        throw new FormatException($"Invalid ID format in line: {line}");

                    string fullName = parts[1].Trim();

                    if (!int.TryParse(parts[2], out int score))
                        throw new InvalidScoreFormatException($"Invalid score format for student {fullName}");

                    students.Add(new Student(id, fullName, score));
                }
            }

            return students;
        }

        public void WriteReportToFile(List<Student> students, string outputFilePath)
        {
            using (StreamWriter sw = new StreamWriter(outputFilePath))
            {
                foreach (var student in students)
                {
                    sw.WriteLine($"{student.FullName} (ID: {student.Id}): Score = {student.Score}, Grade = {student.GetGrade()}");
                }
            }
        }
    }
}
