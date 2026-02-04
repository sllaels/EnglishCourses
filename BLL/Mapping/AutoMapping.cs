using AutoMapper;
using BLL.Dto;
using DAL.Entities;
namespace BLL.Mapping
{
    public class AutoMapping : Profile
    {
        public AutoMapping()
        {
            CreateMap<Course, CourseDto>();
            CreateMap<CourseDto, Course>();
        }
    }
}
