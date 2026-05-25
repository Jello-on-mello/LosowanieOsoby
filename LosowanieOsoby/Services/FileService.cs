using LosowanieOsoby.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LosowanieOsoby.Services
{
    public class FileService
    {
        string basePath = FileSystem.AppDataDirectory;

        public void SaveClass(string className, List<Student> students)
        {
            string path = Path.Combine(basePath, $"{className}.txt");

            List<string> lines = new();

            foreach (var s in students)
            {
                lines.Add($"{s.Name}|{s.IsPresent}|{s.lastSelected}|{s.AnswerCount}");
            }

            File.WriteAllLines(path, lines);
        }

        public List<Student> LoadClass(string className)
        {
            string path = Path.Combine(basePath, $"{className}.txt");

            List<Student> students = new();

            if (!File.Exists(path))
                return students;

            foreach (var line in File.ReadAllLines(path))
            {
                var p = line.Split('|');

                students.Add(new Student(p[0])
                {
                    IsPresent = bool.Parse(p[1]),
                    lastSelected = int.Parse(p[2]),
                    AnswerCount = int.Parse(p[3])
                });
            }

            return students;
        }
    }
}