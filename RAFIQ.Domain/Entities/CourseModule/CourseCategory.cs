using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Entities.CourseModule.Online;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Domain.Entities.CourseModule
{
    public class CourseCategory : BaseEntity
    {
        public string Name { get; set; }
        public bool IsActive { get; set; }

        public ICollection<OnlineCourse> OnlineCourses { get; set; } = new HashSet<OnlineCourse>();
        public ICollection<Batch> Batches { get; set; } = new HashSet<Batch>();
    }
}
