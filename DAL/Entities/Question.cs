

namespace DAL.Entities
{
   public class Question
    {
        public int Id { get; set; } 
        public int LevelTestId {  get; set; }
        public LevelTest? LevelTest{ get; set; }
        public string? Text { get; set; }
        public string? Type { get; set; }
        public ICollection<Answer> Answers { get; set; }=new List<Answer>();
    }
}
