
namespace DAL.Entities
{
   public class Progress
    {
        public int Id { get; set; }
        public string? StudentId {  get; set; }
        public int LessonId {  get; set; }
        public Lesson Lesson { get; set; }
        public DateOnly? Date {  get; set; }
        public int? Score {  get; set; }

    }
}
