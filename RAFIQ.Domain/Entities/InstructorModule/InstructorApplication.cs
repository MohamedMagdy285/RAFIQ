using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Domain.Entities.InstructorModule
{
    public class InstructorApplication : BaseEntity
    {
        public string UserId { get; set; }
        public string ResumeStorageKey { get; set; }
        public WorkPreference WorkPreference { get; set; }
        public ApplicationStauts ApplicationStauts { get; set; } = ApplicationStauts.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int JobRoleId { get; set; }
        public JobRole JobRole { get; set; }
    }
}
