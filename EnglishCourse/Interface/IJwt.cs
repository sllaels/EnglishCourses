
using Microsoft.AspNetCore.Identity;
namespace EnglishCourse.Interface
{
    public interface IJwt
    {
        Task<string> GenerateJwtToken(IdentityUser user);
    }
}
