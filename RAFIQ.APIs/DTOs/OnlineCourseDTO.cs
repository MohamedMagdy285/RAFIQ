using System.ComponentModel.DataAnnotations;

namespace RAFIQ.APIs.DTOs
{
    public class OnlineCourseDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public IFormFile Thumbnail { get; set; }
        public double OnlineCoursePrice { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "CourseCategoryId must be greater than 0.")]
        public int CourseCategoryId { get; set; }
    }
}
