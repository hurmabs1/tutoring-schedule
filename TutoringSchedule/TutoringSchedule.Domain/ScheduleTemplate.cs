namespace TutoringSchedule.Domain
{
    internal class ScheduleTemplate
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public int DurationMinutes { get; set; }
        public SubjectType Subject { get; set; }
        public bool IsActive {  get; set; }

        public ScheduleTemplate(int id, int studentId, DayOfWeek dayOfWeek, TimeSpan startTime,int durationMinutes,SubjectType subject, bool isActive)
        {
            Id = id;
            StudentId = studentId;
            DayOfWeek = dayOfWeek;
            StartTime = startTime;
            DurationMinutes = durationMinutes;
            Subject = subject;
            IsActive = isActive;
        }

    }
}
