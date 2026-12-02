using RAFIQ.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RAFIQ.APIs.DTOs
{
    public class InstructorApplicationDTO
    {
        public IFormFile Resume { get; set; }
        public WorkPreference WorkPreference { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "JobRoleId must be greater than 0.")]
        public int JobRoleId { get; set; }
    }
}
