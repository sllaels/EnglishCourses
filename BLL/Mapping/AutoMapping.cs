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
            CreateMap<Answer, AnswerDto>();
            CreateMap<AnswerDto, Answer>();
            CreateMap<TeacherResponceDto, Teacher>()
            .ForMember(x => x.Id, od=>od.Ignore())
            .ForMember(y => y.Name, od => od.Ignore());
            CreateMap<Teacher, TeacherResponceDto>()
              .ForMember(x => x.PreferredDate, od => od.Ignore())
            .ForMember(y => y.PreferredHour, od => od.Ignore());
            CreateMap<CourseScheduleDto, CourseSchedule>()
          .ForMember(x => x.Id, od => od.Ignore()).ReverseMap();

        }
    }
}
