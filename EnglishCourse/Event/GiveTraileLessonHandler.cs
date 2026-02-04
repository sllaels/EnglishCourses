using MediatR;
using EnglishCourse.Identity;
using EnglishCourse.Entity;
namespace EnglishCourse.Event
{
    public class GiveTraileLessonHandler:INotificationHandler<UserRegisteredEvent>
    {
        private readonly IdentityContext _context;

        public GiveTraileLessonHandler(IdentityContext context)
        {
            _context = context;
        }

        public async Task Handle(UserRegisteredEvent user, CancellationToken cancellationToken)
        {
            var bonus = new UserBonus 
            { UserId=user.userId,
             Quntity=1,
             Type=BonusType.TrailLesson,
            };
           await  _context.UserBonus.AddAsync(bonus);
           await _context.SaveChangesAsync();
        }
    }
}
