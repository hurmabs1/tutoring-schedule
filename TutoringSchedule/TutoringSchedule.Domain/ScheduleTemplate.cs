namespace TutoringSchedule.Domain
{
    public class ScheduleTemplate
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public int DurationMinutes { get; set; }
        public SubjectType Subject { get; set; }
        public bool IsActive {  get; set; }
        public static int Counter = 1;

        public ScheduleTemplate( int studentId, DayOfWeek dayOfWeek, TimeSpan startTime,SubjectType subject, bool isActive = true)
        {
            Id = Counter++;
            StudentId = studentId;
            DayOfWeek = dayOfWeek;
            StartTime = startTime;
            DurationMinutes = 60;
            Subject = subject;
            IsActive = isActive;
        }

    }
}
