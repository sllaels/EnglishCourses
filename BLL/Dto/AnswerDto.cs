using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Dto
{
   public class AnswerDto
    {
        public int Id { get; set; }
        public int QestionId { get; set; }
        public Question? Question { get; set; }
        public string? Text { get; set; }
        public bool? IsCorrect { get; set; }

    }
}
