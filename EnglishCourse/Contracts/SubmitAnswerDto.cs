using BLL.Dto;
namespace EnglishCourse.Contracts
{
    public class SubmitAnswerDto
    {
        public int LevelTestId { get; set; }

        public int QuestionId { get; set; }

        public int SelectedAnswerId { get; set; }

        public AdaptivTest test { get; set; } = new();
    }

}
