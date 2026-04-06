using System;
using System.Collections.Generic;
using BLL.Dto;

namespace BLL.Interfaces
{
    public interface IAdaptiveTestService
    {
        //Task<QuestionDto?> GetNextQuestion(AdaptivTest test);
        Task<bool> SubmitAnswer(AdaptivTest test, int answerId);
        string CalculateFinalLevel(AdaptivTest test);
        public  Task<QuestionDto?> GetNextQuestion(QuestionDto dto);
    }

}
