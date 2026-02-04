
namespace DAL.Entities
{
    public class Result
    {
        public int Id { get; set; }
        public int LevelTestId {  get; set; }
        public LevelTest LevelTest { get; set; }
        public string? StudentId {  get; set; }
        public int Score {  get; set; }
        public string? Level {  get; set; }

    }
}
