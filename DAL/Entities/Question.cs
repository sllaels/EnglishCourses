

namespace DAL.Entities
{
   public class Question
    {
        public int Id { get; set; } 
        public string? Text { get; set; }

        public string Difficulty { get; set; }
        public ICollection<Answer> Answer { get; set; }=new List<Answer>();
    }
}
