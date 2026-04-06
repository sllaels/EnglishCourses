namespace DtoForBlazorAndAPI
{
    public class SubmitAnswerDto
    {
        public int LevelTestId { get; set; }

        public int QuestionId { get; set; }

        public int SelectedAnswerId { get; set; }

        public AdaptiveTestSessionDto test { get; set; } = new();

    }

}
