using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Dto
{
   public class QuestionDto
    {
        public int Id { get; set; }
    
        public string? Text { get; set; }
        public List<AnswerDto> Answers { get; set; }
        public string CurrentDifficulty { get; set; } = "B1";
    }
}
