using System;
using System.Collections.Generic;
using System.Text;

namespace DtoForBlazorAndAPI.Dto
{
    public class CourseDto
    {
        public int Id { get; set; }
        public string? Type { get; set; }
        public string? TeacherId { get; set; }
        public string Name { get; set; }
        public decimal Cost { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }

    }
}
