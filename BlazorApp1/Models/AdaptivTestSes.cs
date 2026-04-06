namespace BlazorApp1.Models
{
    public class AdaptivTestSes
    {
        public int LevelTestId { get; set; }
        public string CurrentDifficulty { get; set; } = "B1";
        public int QuestionsAnswered { get; set; }
        public int CorrectAnswers { get; set; }
    }
}
