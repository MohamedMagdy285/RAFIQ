using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RAFIQ.Domain.Entities.CourseModule.Online;
using RAFIQ.Domain.Entities.StudentModule;
using RAFIQ.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Persistence.Data.Config
{
    public class StudentLessonProgressConfig : IEntityTypeConfiguration<StudentLessonProgress>
    {
        public void Configure(EntityTypeBuilder<StudentLessonProgress> builder)
        {
            builder.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(std => std.StudentId);

            builder.HasOne<Lesson>()
                .WithMany()
                .HasForeignKey(lesson => lesson.LessonId)
                .OnDelete(DeleteBehavior.NoAction); ;
        }
    }
}
