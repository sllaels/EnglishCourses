using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Entities
{
    public class TeacherSchedule
    {
        public int Id { get; set; }
        public Teacher Teacher { get; set; }
        public string TeacherId {  get; set; }
        public DateOnly BusyDate { get; set; }
        public TimeOnly BusyHour {  get; set; }
        public int? StudyGroupId {  get; set; }
        public StudyGroup? StudyGroup { get; set; }
    }
}
