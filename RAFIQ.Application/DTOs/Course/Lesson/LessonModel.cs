using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Course.Lesson
{
    public class LessonModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public VideoSnapshot VideoSnapshot { get; set; }
        //public int DurationInSeconds { get; set; }
        public int SectionId { get; set; }
        public string InstructorId { get; set; }
    }
}
