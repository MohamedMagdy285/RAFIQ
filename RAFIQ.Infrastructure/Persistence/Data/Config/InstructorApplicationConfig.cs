using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RAFIQ.Domain.Entities.InstructorModule;
using RAFIQ.Domain.Enums;
using RAFIQ.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Persistence.Data.Config
{
    public class InstructorApplicationConfig : IEntityTypeConfiguration<InstructorApplication>
    {
        public void Configure(EntityTypeBuilder<InstructorApplication> builder)
        {
            builder.HasOne<AppUser>().WithOne()
                .HasForeignKey<InstructorApplication>(app => app.UserId);

            builder.HasOne(app => app.JobRole)
                .WithMany();

            builder.Property(app => app.WorkPreference)
               .HasConversion(
                  Status => Status.ToString(),             // Enum -> String (Save to DB)
                  Value => Enum.Parse<WorkPreference>(Value)  // String -> Enum (Read from DB)
               );

            builder.Property(app => app.ApplicationStauts)
              .HasConversion(
                 Status => Status.ToString(),             // Enum -> String (Save to DB)
                 Value => Enum.Parse<ApplicationStauts>(Value)  // String -> Enum (Read from DB)
              );
        }
    }
}
