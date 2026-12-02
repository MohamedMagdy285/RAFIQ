using RAFIQ.Application.DTOs.Course.Lesson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Course.Section
{
    public class SectionResponse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public bool IsBonus { get; set; } = false;
        public int CourseId { get; set; }

        public IEnumerable<LessonResponse> Lessons { get; set; } = new HashSet<LessonResponse>();
    }
}
