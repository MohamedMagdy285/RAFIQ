using RAFIQ.Domain.Entities.InstructorModule;
using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Instructor
{
    public class ApplicationResponse
    {
        public int Id { get; set; }
        public string InstructorId { get; set; }    
        public string ResumeURL { get; set; }
        public WorkPreference WorkPreference { get; set; }
        public ApplicationStauts ApplicationStauts { get; set; }
        public DateTime CreatedAt { get; set; }
        public string JobRole { get; set; }
    }
}
