using Microsoft.EntityFrameworkCore;
using RAFIQ.Domain.Entities;
using RAFIQ.Domain.Entities.CourseModule;
using RAFIQ.Domain.Entities.InstructorModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Persistence.Data.DataSeed
{
    public static class RafiqContextSeeder
    {
        public static async Task SeedDataAsync<T>(RafiqContext context, string filePath) where T : BaseEntity
        {
            #region Item Insertion
            if (!await context.Set<T>().AnyAsync())
            {
                var json = await File.ReadAllTextAsync(filePath);
                var items = JsonSerializer.Deserialize<List<T>>(json);

                if (items is not null && items.Count > 0)
                    await context.Set<T>().AddRangeAsync(items);
            }
            #endregion
        }

        public static async Task SeedInfoAsync(RafiqContext context)
        {
            string commonPath = "../RAFIQ.Infrastructure/Persistence/Data/DataSeed";

            await SeedDataAsync<JobRole>(context, $"{commonPath}/JobRoles.json");
            await SeedDataAsync<CourseCategory>(context, $"{commonPath}/CourseCategories.json");

            await context.SaveChangesAsync();
        }
    }
}
