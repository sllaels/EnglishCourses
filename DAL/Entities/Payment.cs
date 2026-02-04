

namespace DAL.Entities
{
    public class Payment
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime DateTime { get; set; }
        public string? StudentId { get; set; } 
        public int StudyGroupId { get; set; }
    }
}
