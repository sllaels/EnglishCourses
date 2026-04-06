using DAL.EF;
using DAL.Entities;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.RepositoryClasses
{
    public class ClassForTest:ITestRepository
    {
        private readonly ContextClass _context;

        public ClassForTest(ContextClass context)
        {
            _context = context;
        }

        public async Task<Question?> GetRandomQuestionByDifficulty(string difficulty)
        {
          
            var query = _context.Questions.Include(a => a.Answer).AsQueryable();

            var result = await query
                .Where(q => q.Difficulty == difficulty)
                .OrderBy(x => Guid.NewGuid())
                .FirstOrDefaultAsync();

            return result;
        }
        public async Task<bool> IsAnswerCorrect(int answerId)
        {
            var answer=await _context.Answers.FindAsync(answerId);
            return answer.IsCorrect == true;

        }
    }
}
