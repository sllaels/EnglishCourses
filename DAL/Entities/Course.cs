

namespace DAL.Entities
{
   public class Course
    {
            public int Id { get; set; }
            public string Name { get; set; }
            public decimal Cost { get; set; }
           public string? Description { get; set; }
           public string? ImageUrl { get; set; }
           public ICollection<Module?> Modules { get; set; } = new List<Module?>();
            public ICollection<StudyGroup?> StudyGroups { get; set; } = new List<StudyGroup?>();
        public ICollection<CourseSchedule?> CourseSchedules { get; set; } = new List<CourseSchedule?>();
    }
}
