using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Domain.Entities.CourseModule.Online
{
    public class OnlineCourse : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string ThumbnailStorageKey { get; set; }
        public double OnlineCoursePrice { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get;set; }
        //
        public OnlineCourseStatus OnlineCourseStatus { get; set; } = OnlineCourseStatus.Available;
        //
        public int CourseCategoryId { get; set; }
        public string InstructorId { get; set; }
        public ICollection<Section> Sections { get; set; } = new HashSet<Section>();
    }
}
