using RAFIQ.Domain.Entities;
using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Instructor
{
    public class InstructorApplicationModel
    {
        public string UserId { get; set; }
        public ResumeSnapshot ResumeSnapshot { get; set; }
        public WorkPreference WorkPreference { get; set; }
        public int JobRoleId { get; set; }
    }
}
