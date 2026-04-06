using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Dto
{
   public class CourseScheduleDto
    {
           
        public int Id { get; set; }
        public string? Duration { get; set; }
        public DateOnly AvailableDate { get; set; }
        public string TypeOfGroup { get; set; }//тип вечерняя дневная и тд
        public string DayType { get; set; }//po chetn or ponechet

    }
}
