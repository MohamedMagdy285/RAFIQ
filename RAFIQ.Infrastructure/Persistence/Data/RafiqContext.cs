using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RAFIQ.Domain.Entities;
using RAFIQ.Domain.Entities.CourseModule;
using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Entities.CourseModule.Online;
using RAFIQ.Domain.Entities.InstructorModule;
using RAFIQ.Domain.Entities.StudentModule;
using RAFIQ.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Persistence.Data
{
    public class RafiqContext : IdentityDbContext<AppUser>
    {
        public RafiqContext(DbContextOptions options):base(options)
        {
            
        }

        override protected void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        }
        
        //Instructor Module
        public DbSet<JobRole> JobRoles { get; set; }
        public DbSet<InstructorApplication> InstructorApplications { get; set; }

        //Course Module
        public DbSet<CourseCategory> CourseCategories { get; set; }
        public DbSet<OnlineCourse> OnlineCourses { get; set; }
        public DbSet<Batch> Batches { get; set; }
        public DbSet<BatchSchedule> BatchSchedules { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<StudentLessonProgress> StudentLessonProgresses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        //
    }
}
