using BLL.Dto;
using BLL.Interfaces;
using DAL.Interfaces;
using DAL.UnitOfWorkClass;
using BLL.Mapping;
using DAL.Entities;
using AutoMapper;
using System.Text.RegularExpressions;

namespace BLL.Services
{
   public class CourseService:ICourseSirvice
    {
      
        private readonly UnitOfWork _uof;
        private readonly IMapper _mapper;
        public CourseService(UnitOfWork uof, IMapper mapper)
        {
            _uof = uof;
            _mapper = mapper;
         
        }
        public async Task<IEnumerable<CourseDto>> GetCoursesAsync()
        {
            var courses = await _uof.Repository<Course>().GetAllAsync();
            return _mapper.Map<IEnumerable<CourseDto>>(courses);
        }
         
    public async Task EntryToCourse(int CourseId,string StudentId)
        {
            var IsStudentInDb = await _uof.Repository<User>().GetByStringIdAsync(StudentId);
            if (IsStudentInDb == null)
            {
             throw  new Exception("Студент не найден");
            }
           var corseId= await _uof.Repository<Course>().GetByIdAsync(CourseId);
            if (corseId == null)
            {
              throw  new Exception("Курс не найден");
            }
            var studyGroup = new StudyGroup
             {
                CourseId = CourseId,
                Students=new List<GroupStudent>
                {
                    new GroupStudent
                    {
                        StudentId = StudentId
                    }
                }
             };
           await _uof.Repository<StudyGroup>().CreateAsync(studyGroup);
            await _uof.SaveChangesAsync();
        }
        public async Task<PaymentResalt> CreatePaymentAsync(string StudentId,int StudyGroupId)
        {
            var IsStudentInDb = await _uof.Repository<User>().GetByStringIdAsync(StudentId);
            if (IsStudentInDb == null)
            {
                throw new Exception("Студент не найден");
            }
            var studyGroup= await _uof.Repository<StudyGroup>().GetByIdAsync(StudyGroupId);
            if (studyGroup == null)
            {
                throw new Exception("Группа не найдена");
            }
            var corse = await _uof.Repository<Course>().GetByIdAsync(studyGroup.CourseId);
            if (corse == null)
            {
                throw new Exception("Курс не найден");
            }
            var pay = new Payment
            {
                StudentId = StudentId,
                StudyGroupId = StudyGroupId,
                 DateTime = DateTime.Now,
                Amount=corse.Coast
            };
           await _uof.Repository<Payment>().CreateAsync(pay);
            await _uof.SaveChangesAsync();
            return new PaymentResalt
             {  
                Success=true,
                StudentId=StudentId
             };

        }
    }
}
