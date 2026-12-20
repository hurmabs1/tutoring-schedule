using TutoringSchedule.Domain;


namespace TutoringSchedule.Cli
{
    internal class InMemoryScheduleRepository
    {
        private List<ScheduleTemplate> _templates = new();

        public void Add(ScheduleTemplate template)
        {
            _templates.Add(template);
        }

        public IEnumerable<ScheduleTemplate> GetAll()
        {
            return _templates.AsReadOnly();
        }
        public void Remove(ScheduleTemplate template)
        {
            _templates.Remove(template);
        }

        public IEnumerable<ScheduleTemplate>? GetByStudentId(int studentId)
        {
            
            return _templates.Where(t=> t.StudentId == studentId).ToList();
        }
    }
}
