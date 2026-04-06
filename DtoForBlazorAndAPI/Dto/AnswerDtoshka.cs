namespace DtoForBlazorAndAPI
{
    public class AnswerDtoshka
    {
        public int Id { get; set; }
        public int QestionId { get; set; }
        public string? Text { get; set; }
        public bool? IsCorrect { get; set; }
    }
}
