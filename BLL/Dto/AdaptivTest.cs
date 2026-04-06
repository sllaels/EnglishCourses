using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Dto
{
    public class AdaptivTest
    {
        public string CurrentDifficulty { get; set; } = "A1";
        public int QuestionsAnswered { get; set; }
        public int CorrectAnswers { get; set; }
    }
}
