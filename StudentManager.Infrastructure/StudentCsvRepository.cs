using StudentManager.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManager.Infrastructure
{
    public class StudentCsvRepository
    {
        private const string filePath = "students.csv";
        public StudentCsvRepository()
        {
            if (!File.Exists(filePath))
            {
                File.Create(filePath);
            }
        }

        public List<Student> All()
        {
            List<Student> students = new List<Student>();

            using (StreamReader reader = new StreamReader(filePath))
            {
                while(!reader.EndOfStream)
                {
                    string line = reader.ReadLine();

                    if (String.IsNullOrEmpty(line))
                    {
                        continue;
                    }

                    string[] values = line.Split(';');

                    if (values.Length != 2)
                    {
                        continue;
                    }

                    string firstName = values[0];
                    string lastName = values[1];

                    Student student = new Student(firstName, lastName);

                    students.Add(student);
                }
            }

            return students;
        }

        public void Add(Student student)
        {
            using(StreamWriter writer = new StreamWriter(filePath, true))
            {
                writer.WriteLine($"{student.FirstName};{student.LastName}");
            }
        }
    }

}
