using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Entities
{
    public class Review
    {
        public int Id { get; set; }
        public string UserId {  get; set; }
        public string CourseName{  get; set;}
        public double Rating {  get; set; }
        public string Comment {  get; set;}
    }
}
