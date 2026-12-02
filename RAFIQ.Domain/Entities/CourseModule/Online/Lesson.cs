using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Domain.Entities.CourseModule.Online
{
    public class Lesson : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string VideoStorageKey { get; set; }
        public int DurationInSeconds { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        public int SectionId { get; set; }

    }
}
