using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Enroll
{
    public class OnlineEnrollmentResponse
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public EnrollmentStatus EnrollmentStatus { get; set; }
        public int CourseId { get; set; }
        public string StudentId { get; set; }
    }
}
