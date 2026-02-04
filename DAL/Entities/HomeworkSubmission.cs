using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    public class HomeworkSubmission
    {
        public int Id { get; set; }
        public int HomeworkId {  get; set; }
        public Homework? Homework { get; set; }
        public string? StudentId {  get; set; }
        public string? AnswerText {  get; set; }
        public DateTime? AnswerDate { get; set; }
        public int? Mark {  get; set; }

    }
}
