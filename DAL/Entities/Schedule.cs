

namespace DAL.Entities
{
    public class Schedule
    {
        public int Id { get; set; }
        public DateTime DateTime { get; set; }
        public string Period {  get; set; }
        public int StudyGroupId {  get; set; }
        public StudyGroup? Courses{ get; set; }


    }
}
