using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Entities.CourseModule.Online;
using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Course.Online
{
    public class OnlineCourseModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public ThumbnailSnapshot ThumbnailSnapshot { get; set; }
        public double OnlineCoursePrice { get; set; }
        public string InstructorId { get; set; }
        public int CourseCategoryId { get; set; }
    }
}
