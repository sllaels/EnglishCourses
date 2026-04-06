namespace EnglishCourse.Contracts
{
    public class AdaptiveTestSessionDto
    {
        public string CurrentDifficulty { get; set; } = "B1";

        public int QuestionsAnswered { get; set; }

        public int CorrectAnswers { get; set; }

        public List<int> AskedQuestionIds { get; set; } = new();
    }

}
