

namespace DAL.Entities
{
    public enum StudyType
    {
        Group=1,
        Individual=2
    }

    public class StudyGroup
    {
        public int Id { get; set; }

        public int CourseId { get; set; }
        public Course? Course { get; set; }
         public StudyType StudyType { get; set; }
        public string? TeacherId { get; set; }
        public const int MaxCount = 10;
        public int? CourseScheduleId {  get; set; }
        public CourseSchedule? CourseSchedule { get; set; }
        public ICollection<GroupStudent> Students { get; set; } = new List<GroupStudent>();
        public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
        public ICollection<Homework> Homeworks { get; set; } = new List<Homework>();
        public ICollection<TeacherSchedule> TeacherSchedules { get; set; } = new List<TeacherSchedule>();
    }
}
