namespace TutoringSchedule.Cli
{

    public class Student
    {
        public string Fullname { get; set; }
        public  int Grade { get; set; }
        public bool IsActive {  get; set; }


        public Student(string name, int grade)
        {
            Fullname = name;
            Grade = grade;
            IsActive = true;
        }
    }
    internal class InMemoryStudentRepository
    {

        private List<Student> _students = new();

        public void Add(Student student)
        {
            _students.Add(student);
        }

        public IEnumerable<Student> GetAll()
        {
            return _students.AsReadOnly();
        }

        public void ArchiveStudent(Student student)
        {
            student.IsActive = false;
        }


    }
}