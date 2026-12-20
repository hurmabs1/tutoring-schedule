using TutoringSchedule.Domain;

namespace TutoringSchedule.Cli
{

    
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