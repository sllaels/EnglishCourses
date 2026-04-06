using AutoMapper;
using BLL.Dto;
using DtoForBlazorAndAPI;
using DtoForBlazorAndAPI.Dto;
using EnglishCourse.Identity.Entity;
namespace EnglishCourse.Mapper
{
    public class Mapping:Profile
    {
        public Mapping()
        {
            CreateMap<AdaptivTest, AdaptiveTestSessionDto>();
            CreateMap<AdaptiveTestSessionDto,AdaptivTest>();
            CreateMap<QuestionDto, QuestionDtoshka>();
            CreateMap<QuestionDtoshka, QuestionDto>();
            CreateMap<TrialLesson,TrialRequest>()
                 .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<TrialRequest, TrialLesson>()
    .ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<TeacherResponceDto, TeacherFilter>();
            CreateMap<TeacherFilter, TeacherResponceDto>();
        }
    }
}
