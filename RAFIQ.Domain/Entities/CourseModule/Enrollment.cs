using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Domain.Entities.CourseModule
{
    public class Enrollment : BaseEntity
    {
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;
        public EnrollmentStatus EnrollmentStatus { get; set; } = EnrollmentStatus.Pending;

        public int? BatchId { get; set; }
        public int? CourseId { get; set; }
        public string StudentId { get; set; }

    }
}
