using BLL.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Interfaces
{
    internal interface ICourseSirvice
    {
        public Task<IEnumerable<CourseDto>> GetCoursesAsync();
        Task EntryToCourse(int CourseId, string StudentId);
        Task<PaymentResalt> CreatePaymentAsync(string StudentId, int StudyGroupId);
    }
}
