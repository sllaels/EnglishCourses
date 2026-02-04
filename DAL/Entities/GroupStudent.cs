using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
   public class GroupStudent
    {
        public int Id { get; set; }

        public int StudyGroupId { get; set; }
        public StudyGroup StudyGroup { get; set; } = null!;

        public string? StudentId { get; set; }
    }
}
