using System;
using System.Collections.Generic;
using System.Text;

namespace TutoringSchedule.Domain
{
    public class Student
    {
        public string Fullname { get; set; }
        public int Grade { get; set; }
        public bool IsActive { get; set; }


        public Student(string name, int grade)
        {
            Fullname = name;
            Grade = grade;
            IsActive = true;
        }
    }
}
