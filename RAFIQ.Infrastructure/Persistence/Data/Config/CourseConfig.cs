using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RAFIQ.Domain.Entities.CourseModule;
using RAFIQ.Domain.Entities.CourseModule.Online;
using RAFIQ.Domain.Enums;
using RAFIQ.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Persistence.Data.Config
{
    public class CourseConfig : IEntityTypeConfiguration<OnlineCourse>
    {
        public void Configure(EntityTypeBuilder<OnlineCourse> builder)
        {
            builder.HasOne<CourseCategory>()
                .WithMany(category => category.OnlineCourses)
                .HasForeignKey(course => course.CourseCategoryId);

            builder.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(course => course.InstructorId);

            builder.HasMany(course => course.Sections)
                .WithOne(section => section.Course)
                .HasForeignKey(section => section.CourseId);

            builder.Property(onlineCrs => onlineCrs.OnlineCourseStatus)
             .HasConversion(
                Status => Status.ToString(),             // Enum -> String (Save to DB)
                Value => Enum.Parse<OnlineCourseStatus>(Value)  // String -> Enum (Read from DB)
             );

        }
    }
}
