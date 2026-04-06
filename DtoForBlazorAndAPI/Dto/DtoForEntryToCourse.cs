using System;
using System.Collections.Generic;
using System.Text;

namespace DtoForBlazorAndAPI.Dto
{
    public class DtoForEntryToCourse
    {
        public int CourseId { get; set; }
        public string UserId { get; set; }
        public string? TeacherId { get; set; } 
        public DateTime? Date { get; set; }
        public DateTime? Hour { get; set; }
       public int? courseScheduleId {  get; set; }
    }
}
