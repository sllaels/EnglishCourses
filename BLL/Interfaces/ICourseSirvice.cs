using BLL.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Interfaces
{
    public interface ICourseSirvice
    {
         Task<int> CreatePayment(string studentId, int courseId);
        Task EnrollGroupCourse(string studentId, int courseId, int courseScheduleId);
        Task IndividulCourse(string studentId, int courseId, string teacherId, DateOnly date, TimeOnly hour);
        Task<IEnumerable<TeacherResponceDto>> GetAvailableTeachersAsync(TeacherResponceDto filters);
        Task<IEnumerable<CourseDto>> GetCoursesAsync();
          Task<List<CourseScheduleDto>> GetCoursesScheduleAsync(int courseId);
    }
}
