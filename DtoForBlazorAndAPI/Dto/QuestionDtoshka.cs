namespace DtoForBlazorAndAPI
{
    public class QuestionDtoshka
    {
        public int Id { get; set; }
        public string? Text { get; set; }
        public string CurrentDifficulty { get; set; } = "B1";
        public List<AnswerDtoshka> Answers { get; set; } = new();
    }
}
