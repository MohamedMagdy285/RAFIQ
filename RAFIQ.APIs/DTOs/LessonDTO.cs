namespace RAFIQ.APIs.DTOs
{
    public class LessonDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public IFormFile Video { get; set; }
        //public int DurationInSeconds { get; set; }
        public int SectionId { get; set; }
    }
}
