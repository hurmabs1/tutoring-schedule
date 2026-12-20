using System;
using System.Collections.Generic;
using System.Text;

namespace TutoringSchedule.Domain
{
    public class Student
    {
        public string Fullname { get; set; }
        public int Id {  get; set; }

        public string ParentFullName { get; set; }

        public string ParentPhone { get; set; }

        public string? StudentPhone { get; set; }
        public int Grade { get; set; }
        public bool IsActive { get; set; }

        public static int Counter = 1;


        public Student(string name, int grade, string parentFullName, string parentPhone, string? studentPhone)
        {
            Id = Counter++;
            Fullname = name;
            Grade = grade;
            IsActive = true;
            ParentFullName = parentFullName;
            ParentPhone = parentPhone;
            StudentPhone = studentPhone;
        }
    }
}
