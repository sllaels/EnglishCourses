
using MediatR;

namespace EnglishCourse.Event
{
    public record UserRegisteredEvent(string userId):INotification;
  
}
