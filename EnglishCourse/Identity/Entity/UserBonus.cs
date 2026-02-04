using System;
using System.Collections.Generic;
using System.Text;

namespace EnglishCourse.Entity
{
    public enum BonusType
    {
        TrailLesson=1
    }
    public class UserBonus
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public BonusType Type { get; set; }
    public int Quntity {  get; set; }
    }
}
