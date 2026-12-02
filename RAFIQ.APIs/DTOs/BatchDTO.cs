using RAFIQ.Application.DTOs.Course.Online;
using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Enums;

namespace RAFIQ.APIs.DTOs
{
    public class BatchDTO
    {
        public string CourseTitle { get; set; }
        public string Description { get; set; }
        public IFormFile ThumbnailSnapshot { get; set; } //file with data
        public int Round { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public LocationSnapShot LocationSnapShot { get; set; }

        public double Price { get; set; }
        public BatchStatus BatchStatus { get; set; }
        public int MaxCapacity { get; set; }

        public int CourseCategoryId { get; set; }
        public string InstructorId { get; set; }
    }
}
