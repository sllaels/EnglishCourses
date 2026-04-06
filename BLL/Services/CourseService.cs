using AutoMapper;
using AutoMapper.QueryableExtensions;
using BLL.Dto;
using BLL.Interfaces;
using BLL.Mapping;
using DAL.EF;
using DAL.Entities;
using DAL.Interfaces;
using DAL.RepositoryClasses;
using DAL.UnitOfWorkClass;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace BLL.Services
{
   public class CourseService:ICourseSirvice
    {
      
        private readonly IUnitOfWork _uof;
        private readonly IMapper _mapper;
   
        public CourseService(IUnitOfWork uof, IMapper mapper)
        {
            _uof = uof;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CourseDto>> GetCoursesAsync()
        {
            var courses = await _uof.Repository<Course>().GetAllAsync();
            return _mapper.Map<IEnumerable<CourseDto>>(courses);
        }
        public async Task<List<CourseScheduleDto>> GetCoursesScheduleAsync(int courseId)
        {
            var courses =  await _uof.Repository<CourseSchedule>().GetAsQueryable().Where(x=>x.CourseId==courseId).ToListAsync();
            return _mapper.Map<List<CourseScheduleDto>>(courses);
        }
        public async Task<IEnumerable<TeacherResponceDto>> GetAvailableTeachersAsync(TeacherResponceDto filters)
        {
            var query = _uof.Repository<Teacher>().GetAsQueryable()
                .Include(t => t.StudyGroups)
                .Include(t => t.TeacherSchedules) 
                .AsQueryable();

            if (!string.IsNullOrEmpty(filters.EnglishLevel))
            {
                query = query.Where(t => t.EnglishLevel == filters.EnglishLevel);
            }

           
            if (filters.IsNativeSpeaker)
            {
                query = query.Where(t => t.IsNativeSpeaker == true);
            }

            if (filters.PreferredDate.HasValue)
            {
                DateOnly searchDate = DateOnly.FromDateTime(filters.PreferredDate.Value);
                query = query.Where(t => !t.TeacherSchedules.Any(s => s.BusyDate == searchDate));
            }
            if (filters.PreferredHour.HasValue)
            {
                var h = TimeOnly.FromDateTime(filters.PreferredHour.Value);
                query = query.Where(t => !t.TeacherSchedules.Any(s =>
                    s.BusyHour.Hour == h.Hour && s.BusyHour.Minute == h.Minute));
            }
             query = query
                .OrderByDescending(t => t.YearsOfExperience)
                .ThenBy(t => t.StudyGroups.Count);
            return await query
          .ProjectTo<TeacherResponceDto>(_mapper.ConfigurationProvider)
          .ToListAsync();
        }
        public async Task IndividulCourse(string studentId, int courseId, string teacherId, DateOnly date, TimeOnly hour)
        {
           
            var isBusy = await _uof.Repository<TeacherSchedule>().GetAsQueryable()
                .AnyAsync(x => x.TeacherId == teacherId && x.BusyDate == date && x.BusyHour == hour);

            if (isBusy)
            {
                throw new Exception("Учитель уже занят в это время. Пожалуйста, выберите другое время.");
            }

            var studentExistInCourse = await _uof.Repository<Enrollment>()
                .GetAsQueryable()
                .AnyAsync(x => x.StudentId == studentId && x.CourseId == courseId);

            if (studentExistInCourse)
            {
                throw new Exception("Студент уже приобрел этот курс.");
            }

            var group = new StudyGroup()
            {
                CourseId = courseId,
                StudyType = StudyType.Individual,
                TeacherId = teacherId,
            };
            await _uof.Repository<StudyGroup>().CreateAsync(group);
            await _uof.SaveChangesAsync();
            var groupStudent = new GroupStudent()
            {
                StudentId = studentId,
                StudyGroupId = group.Id, 
            };
            await _uof.Repository<GroupStudent>().CreateAsync(groupStudent);
            var enrollment = new Enrollment
            {
                CourseId = courseId,
                StudyGroupId = group.Id, 
                StudentId = studentId,
                PurchaseDate = DateTime.Now,
                SelectedTeacherId= teacherId,
                SelectedHour= hour,
                SelectedDate=date
         
            };
            await _uof.Repository<Enrollment>().CreateAsync(enrollment);
            var teacherSchedule = new TeacherSchedule
            {
                TeacherId = teacherId,
                BusyDate = date,
                BusyHour = hour,
                StudyGroup = group 
            };
            await _uof.Repository<TeacherSchedule>().CreateAsync(teacherSchedule);
            await _uof.SaveChangesAsync();
        }
        public async Task EnrollGroupCourse(string studentId, int courseId, int courseScheduleId)
        {
            var availableGroup = await _uof.Repository<StudyGroup>()
                .GetAsQueryable()
                .Include(g => g.Students)
                .FirstOrDefaultAsync(g => g.CourseId == courseId &&
                                          g.StudyType == StudyType.Group &&
                                          g.CourseScheduleId == courseScheduleId && 
                                          g.Students.Count < StudyGroup.MaxCount);

            var enrollment = new Enrollment
            {
                CourseId = courseId,
                StudentId = studentId,
                PurchaseDate = DateTime.Now,
                CourseScheduleId = courseScheduleId
            };

            if (availableGroup != null)
            {
                await _uof.Repository<GroupStudent>().CreateAsync(new GroupStudent
                {
                    StudentId = studentId,
                    StudyGroupId = availableGroup.Id
                });
                enrollment.StudyGroupId = availableGroup.Id;
            }
            else
            {
                var teacher = await _uof.Repository<Teacher>().GetAsQueryable()
                    .OrderBy(t => t.StudyGroups.Count).FirstOrDefaultAsync();

                var newGroup = new StudyGroup
                {
                    CourseId = courseId,
                    StudyType = StudyType.Group,
                    TeacherId = teacher?.Id,
                    CourseScheduleId = courseScheduleId 
                };
                await _uof.Repository<StudyGroup>().CreateAsync(newGroup);

                await _uof.Repository<GroupStudent>().CreateAsync(new GroupStudent
                {
                    StudentId = studentId,
                    StudyGroup = newGroup
                });
                enrollment.StudyGroup = newGroup;
            }

            await _uof.Repository<Enrollment>().CreateAsync(enrollment);
            await _uof.SaveChangesAsync();
        }
        public async Task<int> CreatePayment(string studentId, int courseId)
        {
            var course = await _uof.Repository<Course>().GetAsQueryable()
                .FirstOrDefaultAsync(x => x.Id == courseId);

            if (course == null)
            {
                throw new Exception("Курс не найден");
            }

            var payment = new Payment()
            {
                StudentId = studentId,
                CourseId = courseId,
                Amount = course.Cost, 
                DateTime = DateTime.UtcNow, 
            };

            await _uof.Repository<Payment>().CreateAsync(payment);
            await _uof.SaveChangesAsync();

            return payment.Id;
        }

    }
}
