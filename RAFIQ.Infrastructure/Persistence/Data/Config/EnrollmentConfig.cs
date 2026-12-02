using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RAFIQ.Domain.Entities.CourseModule;
using RAFIQ.Domain.Entities.CourseModule.Offline;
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
    public class EnrollmentConfig : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {

            builder.HasOne<AppUser>().WithMany().HasForeignKey(stId => stId.StudentId);

            builder.HasOne<OnlineCourse>().WithMany().HasForeignKey(onlineCrs => onlineCrs.CourseId);

            builder.HasOne<Batch>().WithMany().HasForeignKey(batch => batch.BatchId);

            builder.Property(enroll => enroll.EnrollmentStatus)
             .HasConversion(
                Status => Status.ToString(),             // Enum -> String (Save to DB)
                Value => Enum.Parse<EnrollmentStatus>(Value)  // String -> Enum (Read from DB)
             );
        }
    }
}
