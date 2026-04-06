

namespace DAL.Entities
{
    public class Payment
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime DateTime = DateTime.Now;
        public string? StudentId { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }
        public StudyType StudyType { get; set; }
    }
}
