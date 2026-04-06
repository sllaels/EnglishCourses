using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DAL.Entities;

namespace DAL.EF
{
    public class ContextClass : DbContext
    {
        public ContextClass(DbContextOptions<ContextClass> options):base(options)
        { }
        public DbSet<Answer> Answers { get;set;}
        public DbSet<Attendance> Attendances {  get; set; }
        public DbSet<Cost> Costs { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<GroupStudent> GroupStudents { get; set; }
        public DbSet<Homework> Homeworks { get; set; }
        public DbSet<HomeworkSubmission> HomeworkSubmissions { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Progress> Progreses { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Result> Results { get; set; }
        public DbSet<Schedule> Scheduls { get; set; }
        public DbSet<StudyGroup> StudyGroups { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<CourseSchedule> CourseSchedules { get; set; }
    }
}
