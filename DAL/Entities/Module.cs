

namespace DAL.Entities
{
    public class Module
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Hours {  get; set; }
        public int CoursId { get; set; }
        public Course? Course { get; set; }
        public ICollection<Lesson> Lessons { get; set; }=new List<Lesson>();
    }
}
