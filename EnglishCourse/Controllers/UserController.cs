using EnglishCourse.Contracts;
using EnglishCourse.Entity;
using EnglishCourse.Event;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EnglishCourse.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private UserManager<IdentityUser> _userManager;
        private SignInManager<IdentityUser> _userSign;
        private IMediator _mediator;
        public UserController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> userSign,IMediator mediator)
        {
            _userManager = userManager;
            _userSign = userSign;
            _mediator = mediator;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(ForLogin forLogin)
        {
            if (!ModelState.IsValid) { return BadRequest(ModelState); }
            var result = await _userSign.PasswordSignInAsync(forLogin.Email, forLogin.Password,forLogin.RememberMe, lockoutOnFailure: false);
            if(!result.Succeeded)
                return Unauthorized("Неверный логин или пароль");

            return Ok(new { message = "Вы вошли в систему" });
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(ForRegistration registration)
        {
            if (!ModelState.IsValid) { return BadRequest(ModelState); }
            var user = new IdentityUser
            {UserName= registration.Email,
            Email=registration.Email,
            PhoneNumber=registration.PhoneNumber,
            };
            var res= await _userManager.CreateAsync(user,registration.Password);
            if (!res.Succeeded)
                return BadRequest(res.Errors);
            await _mediator.Publish(new UserRegisteredEvent(user.Id));
            return Ok(new { message = "Регистрация успешна" });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await _userSign.SignOutAsync();
            return Ok(new { message = "Вы вышли из системы" });
        }
    }
}
