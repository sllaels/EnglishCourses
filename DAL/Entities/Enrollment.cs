using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Entities
{
    public class Enrollment
    {   public int Id { get; set; }

            public string StudentId { get; set; } = null!;
            public int CourseId { get; set; }

            public int StudyGroupId { get; set; }
            public StudyGroup? StudyGroup { get; set; }
            public int? CourseScheduleId { get; set; }
            public CourseSchedule? CourseSchedule { get; set; }
            public string? SelectedTeacherId { get; set; }
            public DateOnly? SelectedDate { get; set; }
            public TimeOnly? SelectedHour { get; set; }
            public DateTime PurchaseDate { get; set; } = DateTime.Now;
        
    }
}
