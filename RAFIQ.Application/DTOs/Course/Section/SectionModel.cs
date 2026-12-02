using RAFIQ.Domain.Entities.CourseModule.Online;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Course.Section
{
    public class SectionModel
    {
        public string Title { get; set; }
        public bool IsBonus { get; set; }
        public int CourseId { get; set; }
        public string InstructorId { get; set; }
    }
}
