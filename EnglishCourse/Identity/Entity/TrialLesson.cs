using System.ComponentModel.DataAnnotations;

namespace EnglishCourse.Identity.Entity
{
    public class TrialLesson
    {
        public int Id { get; set; }

        public string Name { get; set; }
 
        public string Phone { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
