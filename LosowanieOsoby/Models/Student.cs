using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LosowanieOsoby.Models
{
    public class Student
    {
        public string Name { get; set; }

        public bool IsPresent { get; set; } = true;

        public int lastSelected { get; set; } = 0;

        public int AnswerCount { get; set; } = 0;

        public Student(string name)
        {
            Name = name;
        }
    }
}