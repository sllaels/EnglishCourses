using System;
using System.Collections.Generic;
using System.Text;

namespace DtoForBlazorAndAPI.Dto
{
    public class TeacherFilter
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public int? YearsOfExperience { get; set; }
        public string? EnglishLevel { get; set; }
        public bool IsNativeSpeaker { get; set; }
        public DateTime? PreferredDate { get; set; }
        public DateTime? PreferredHour { get; set; }
    }
}
