

namespace DAL.Entities
{
   public class Homework
    {
        public int Id { get; set; }
        public string? Title {  get; set; }
        public string? Description { get; set; }
        public string? TeacherId {  get; set; }
        public DateOnly CreatedAt { get; set; }
        public DateTime DeadLine { get; set; }
        public int StudyGroupId { get; set; }
        public StudyGroup GroupCourse { get; set; } = null!;

        public ICollection<HomeworkSubmission> Submissions { get; set; } = new List<HomeworkSubmission>();
    }
}
