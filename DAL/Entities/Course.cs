

namespace DAL.Entities
{
   public class Course
    {
        public int Id { get; set; }
        public string? Type { get; set; }
        public decimal Coast {  get; set; }
        public string? TeacherId { get; set; }
        public ICollection<Module> Moduls { get; set; } = new List<Module>();
        public ICollection<StudyGroup> GroupCourses{ get; set; } = new List<StudyGroup>();
    }
}
