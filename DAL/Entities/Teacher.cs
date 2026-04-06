using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Entities
{
    public class Teacher
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string EnglishLevel { get; set; }
        public bool IsNativeSpeaker { get; set; }
        public int YearsOfExperience { get; set; }

        public ICollection<StudyGroup> StudyGroups { get; set; } = new List<StudyGroup>();
        public ICollection<TeacherSchedule> TeacherSchedules { get; set; } = new List<TeacherSchedule>();
    }
}
