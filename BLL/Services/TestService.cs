using AutoMapper;
using BLL.Dto;
using BLL.Interfaces;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class TestService:IAdaptiveTestService
    {
        private readonly ITestRepository _testRepository;
        private readonly IMapper _mapper;
        public TestService(ITestRepository testRepository,IMapper mapper)
        {
            _testRepository = testRepository;
            _mapper = mapper;
        }
        private List<string> levels = new () { "A1", "A2" , "B1" , "B2" , "C1", "C2" };

        //datatable 
        public async Task<QuestionDto?> GetNextQuestion(QuestionDto dto)
        {
            var question = await _testRepository.GetRandomQuestionByDifficulty(dto.CurrentDifficulty);
            return new QuestionDto
            {
                Id = question.Id,
                Text = question.Text,
                Answers = question.Answer.Select(a => new AnswerDto { Id = a.Id, Text = a.Text })
               .ToList()
            };
        }

        public async Task<bool> SubmitAnswer(AdaptivTest test, int answerId)
        {
          var isCorrect= await _testRepository.IsAnswerCorrect(answerId);

            test.QuestionsAnswered++;
            if (isCorrect)
            {
                test.CorrectAnswers++;
                IncreaceDiffic(test);
            }
            else
            {
                DecreaseDiffic(test);
            }
            return isCorrect;
        }
        private void IncreaceDiffic(AdaptivTest test)
        {
            if (string.IsNullOrWhiteSpace(test.CurrentDifficulty))
            {
                test.CurrentDifficulty = "A1";
                return;
            }

            var index = levels.IndexOf(test.CurrentDifficulty.Trim());

            if (index >= 0 && index < levels.Count - 1)
            {
                test.CurrentDifficulty = levels[index + 1];
            }
        }
        private void DecreaseDiffic(AdaptivTest test)

        {
            if (string.IsNullOrWhiteSpace(test.CurrentDifficulty))
            {
                test.CurrentDifficulty = "A1";
                return;
            }
            var index=levels.IndexOf(test.CurrentDifficulty.Trim());
            if( index>0)
            {
                test.CurrentDifficulty=levels[index-1];
            }
        }
        public string CalculateFinalLevel(AdaptivTest test)
        {
            return test.CurrentDifficulty;
        }
    }
}
