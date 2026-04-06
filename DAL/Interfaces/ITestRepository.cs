using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Interfaces
{
    public interface ITestRepository
    {
        Task<Question?> GetRandomQuestionByDifficulty(string difficulty);
        Task<bool> IsAnswerCorrect(int answerId);
        
    }

}
