using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Dto
{
   public  class TeacherDto
    {
        public string EnglishLevel { get; set; }
        public bool IsNativeSpeaker { get; set; }
        public int YearsOfExperience { get; set; }
       public DateTime? PreferredDate {  get; set; }
       public DateTime? PreferredHour { get; set; }
    }
}
