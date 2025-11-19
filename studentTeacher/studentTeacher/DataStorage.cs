using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace studentTeacher
{
    internal class DataStorage
    {
        public static List<Person> People = new List<Person>();
        public static List<Mark> Marks = new List<Mark>();

        public static void SaveToTxtFile(string path = "data.txt")
        {
            using (StreamWriter writer = new StreamWriter(path))
            {
                foreach (var person in People)
                {
                    string line = $"{person.Name}|{person.Email}|{person.FN}|{person.Phone}|{person.EGN}|{person.Role}";
                    writer.WriteLine(line);
                }
            }
        }

        public static void LoadFromTxtFile(string path = "data.txt")
        {
            People.Clear();

            if (!File.Exists(path))
                return;

            string[] lines = File.ReadAllLines(path);

            foreach (string line in lines)
            {
                string[] parts = line.Split('|');

                if (parts.Length == 6)
                {
                    Person person = new Person
                    {
                        Name = parts[0],
                        Email = parts[1],
                        FN = parts[2],
                        Phone = parts[3],
                        EGN = int.TryParse(parts[4], out int egn) ? egn : 0,
                        Role = parts[5]
                    };

                    People.Add(person);
                }
            }
        }

        public static void SaveMarksToTxtFile(string path = "marks.txt")
        {
            using (StreamWriter writer = new StreamWriter(path))
            {
                foreach (var mark in Marks)
                {
                    string line = $"{mark.StudentName}|{mark.StudentFN}|{mark.Subject}|{mark.Grade}";
                    writer.WriteLine(line);
                }
            }
        }

        public static void LoadMarksFromTxtFile(string path = "marks.txt")
        {
            Marks.Clear();
            if (!File.Exists(path))
                return;

            string[] lines = File.ReadAllLines(path);
            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                if (parts.Length == 4)
                {
                    Mark mark = new Mark
                    {
                        StudentName = parts[0],
                        StudentFN = parts[1],
                        Subject = parts[2],
                        Grade = double.TryParse(parts[3], out double g) ? g : 0
                    };
                    Marks.Add(mark);
                }
            }
        }
    }

}
