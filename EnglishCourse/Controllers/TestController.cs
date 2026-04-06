using AutoMapper;
using BLL.Dto;
using BLL.Interfaces;
using BLL.Services;
using DtoForBlazorAndAPI;
using EnglishCourse.Contracts;
using Microsoft.AspNetCore.Mvc;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace EnglishCourse.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private IAdaptiveTestService _testService;
        private IMapper _mapper;
        public TestController(IAdaptiveTestService testService, IMapper mapper)
        {
            _testService = testService;
            _mapper = mapper;
        }


        [HttpPost("next")]
        public async Task<IActionResult> GetQuestion([FromBody] QuestionDtoshka dto)
        {
            try
            {
                var dt = _mapper.Map<QuestionDto>(dto);
                var question = await _testService.GetNextQuestion(dt);

                if (question == null) return NotFound("Вопрос не найден в базе");

                return Ok(question);
            }
            catch (Exception ex)
            {
                {
                    return StatusCode(500, ex.Message);
                }
            }

        }
            [HttpPost("answer")]

            public async Task<IActionResult> Answer([FromBody] SubmitAnswerDto dto)
            {
            var adapt=_mapper.Map<AdaptivTest>(dto.test);
                var isCorrect = await _testService.SubmitAnswer(adapt, dto.SelectedAnswerId);
            var updatedSession = _mapper.Map<AdaptiveTestSessionDto>(adapt);
            return Ok(new { isCorrect, test = updatedSession });
            }


        }

    }
