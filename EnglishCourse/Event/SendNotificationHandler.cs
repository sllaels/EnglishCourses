using EnglishCourse.Entity;
using EnglishCourse.Identity;
using EnglishCourse.Identity.Entity;
using MediatR;

namespace EnglishCourse.Event
{
    public class SendNotificationHandler:INotificationHandler<UserRegisteredEvent>
    {
        private readonly IdentityContext _context;

        public SendNotificationHandler(IdentityContext context)
        {
            _context = context;
        }

        public async Task Handle(UserRegisteredEvent user, CancellationToken cancellationToken)
        {
            var notif = new Notification
            {
                UserId=user.userId,
                Title= "Бонус за регистрацию ",
                Messange= "Вам начислен 1 пробный урок",
            };
           await _context.Notifications.AddAsync(notif);
            await _context.SaveChangesAsync();
        }
    }
}

