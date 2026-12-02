using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Domain.Entities.CourseModule.Online
{
    public class Section : BaseEntity
    {
        public string Title { get; set; }
        public bool IsBonus { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        [ForeignKey("Course")]
        public int CourseId { get; set; }
        public OnlineCourse Course { get; set; }
        public ICollection<Lesson> Lessons { get; set; } = new HashSet<Lesson>();
    }
}
