using AutoMapper;
using BLL.Dto;
using BLL.Interfaces;
using DtoForBlazorAndAPI.Dto;
using EnglishCourse.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace EnglishCourse.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class CourseController : ControllerBase
    {
        private ICourseSirvice _courseSirvice;
        private IMapper _map;
        private UserManager<IdentityUser> _userManager;
        public CourseController(ICourseSirvice courseSirvice, IMapper map, UserManager<IdentityUser> userManager)
        {
            _courseSirvice = courseSirvice;
            _map = map;
           _userManager = userManager;
        }
        [HttpGet("AllCourses")]
        public async Task<IActionResult> GetAllCourses()
        {
             var courses = await _courseSirvice.GetCoursesAsync();
                   return Ok(courses);
        }
        [HttpPost("GetTeacher")]
        public async Task<IActionResult> GetTeacher(TeacherResponceDto filter)
        {
            var teachers = await _courseSirvice.GetAvailableTeachersAsync(filter);
            var response = _map.Map<List<TeacherFilter>>(teachers);
            return Ok(response);
        }
        [HttpGet("GetCourseSchedule/{courseId}")]
        public async Task<IActionResult> GetCourseShedule(int courseId)
        {
            var response = await _courseSirvice.GetCoursesScheduleAsync(courseId);
            return Ok(response);
        }

        [HttpPost("EntryToIndividualCourse")]
        public async Task<IActionResult> EntryToIndividualCourse([FromBody] DtoForEntryToCourse dto)
        {
            try {

                if (!dto.Date.HasValue || !dto.Hour.HasValue)
                {
                    return BadRequest(new { error = "Необходимо выбрать дату и время занятия" });
                }

                await _courseSirvice.IndividulCourse(
                    dto.UserId,
                    dto.CourseId,
                    dto.TeacherId,
                    DateOnly.FromDateTime(dto.Date.Value), 
                    TimeOnly.FromDateTime(dto.Hour.Value) 
                );
                return Ok(new { message = "Вы успешно записаны на индивидуальный курс" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message
                });
            }
        }
 
        [HttpPost("EntryToGroupCourse")]
        public async Task<IActionResult> EntryToGroupCourse([FromBody] DtoForEntryToCourse dto)
        {
            try
            {
                await _courseSirvice.EnrollGroupCourse(dto.UserId, dto.CourseId,dto.courseScheduleId.Value);
                return Ok(new { message = "Вы успешно записаны на  курс" });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = ex.Message
                });
            }
        }
        [HttpPost("CreatePayment")]
        public async Task<IActionResult> CreatePayment([FromBody] DtoForEntryToCourse dto)
        {
            try
            {
                var paymentId = await _courseSirvice.CreatePayment(dto.UserId, dto.CourseId);

                if (paymentId > 0)
                {
                    var user = await _userManager.FindByIdAsync(dto.UserId);
                    if (user == null)
                    {
                        return NotFound("Пользователь не найден");
                    }

                    var isInRole = await _userManager.IsInRoleAsync(user, "Student");
                    if (!isInRole)
                    {
                        await _userManager.AddToRoleAsync(user, "Student");
                    }
                    return Ok(new { PaymentId = paymentId, Message = "Платеж создан, роль Student назначена" });
                }
                return BadRequest("Не удалось создать платеж");
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

    }
}
