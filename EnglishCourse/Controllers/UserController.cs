using EnglishCourse.Contracts;
using EnglishCourse.Identity;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using EnglishCourse.Interface;
using DtoForBlazorAndAPI.Dto;
using System.Runtime.CompilerServices;
using AutoMapper;
using EnglishCourse.Identity.Entity;

namespace EnglishCourse.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private UserManager<IdentityUser> _userManager;
        private SignInManager<IdentityUser> _userSign;
        private IMediator _mediator;
        private readonly IdentityContext _context;
        private IJwt _jwt;
        private IMapper _map;
        public UserController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> userSign,IMediator mediator, IdentityContext context,IJwt jwt,IMapper map)
        {
            _userManager = userManager;
            _userSign = userSign;
            _mediator = mediator;
            _context = context;
            _jwt = jwt;
            _map = map;
          
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(ForLogin forLogin)
        {
            if (!ModelState.IsValid) { return BadRequest(ModelState); }
            var result = await _userSign.PasswordSignInAsync(forLogin.Email, forLogin.Password,forLogin.RememberMe, lockoutOnFailure: false);
            var user=await _userManager.FindByEmailAsync(forLogin.Email);
            if(!result.Succeeded)
                return Unauthorized("Неверный логин или пароль");
            var token = await _jwt.GenerateJwtToken(user);
            return Ok(new { token= token,message = "Вы вошли в систему" });
        }
     
        [HttpPost("register")]
        public async Task<IActionResult> Register(ForRegistration registration)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var email = registration.Email.Trim().ToLower();

            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser != null)
                return BadRequest(new { message = "Пользователь с таким email уже зарегистрирован" });

            var user = new IdentityUser
            {
                UserName = email,
                Email = email,
                PhoneNumber = registration.PhoneNumber
            };

            var res = await _userManager.CreateAsync(user, registration.Password);
            var roleResult = await _userManager.AddToRoleAsync(user, "Visitor");
            if (!roleResult.Succeeded)
            {
                return BadRequest(roleResult.Errors);
            }
            if (!res.Succeeded)
                return BadRequest(res.Errors);
            var token = await _jwt.GenerateJwtToken(user);

            return Ok(new {userId=user.Id,token=token, message = "Регистрация успешна" });

        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await _userSign.SignOutAsync();
            return Ok(new { message = "Вы вышли из системы" });
        }
        [HttpGet("notification{userId}")]
        public async Task<IActionResult> SendMassenge(string userId)
        {
            var notif = await _context.Notifications.Where(i => i.UserId == userId).ToListAsync();
            return Ok(notif);
        }
        [HttpPost("trial")]
       
        public async Task<IActionResult> GetTrial(TrialRequest model)
        {
           
            var phoneExists = await _context.TrialLessons.AnyAsync(x => x.Phone == model.Phone);
            if (phoneExists)
            {
                return BadRequest(new { message = "Пользователь с таким номером уже зарегистрирован" });
            }
            var user = new IdentityUser
            {
                UserName = model.Email, 
                Email = model.Email,
                PhoneNumber = model.Phone
            };
            var res = await _userManager.CreateAsync(user);

            if (!res.Succeeded)
                return BadRequest(res.Errors);

            var roleResult = await _userManager.AddToRoleAsync(user, "Visitor");
            if (!roleResult.Succeeded)
            {
                return BadRequest(roleResult.Errors);
            }
            var trialLesson = _map.Map<TrialLesson>(model);

            await _context.TrialLessons.AddAsync(trialLesson);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
