using RAFIQ.Application.DTOs.Course.Section;
using RAFIQ.Domain.Entities.CourseModule.Online;
using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Course.Online
{
    public class OnlineCourseResponse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Thumbnail { get; set; }
        public double OnlineCoursePrice { get; set; }
        public OnlineCourseStatus OnlineCourseStatus { get; set; }
        public int CourseCategoryId { get; set; }
        public string InstructorId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public IEnumerable<SectionResponse> Sections { get; set; } = new HashSet<SectionResponse>();

    }
}
