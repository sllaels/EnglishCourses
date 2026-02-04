

namespace DAL.Entities
{
   public class Attendance
    {
        public int Id { get; set; }
        public int LessonId { get; set; }
        public Lesson? Lesson { get; set; }
        public string? StudentId {  get; set; }
        public DateOnly Date {  get; set; }
        public bool IsAttend { get; set; }
    }
}
