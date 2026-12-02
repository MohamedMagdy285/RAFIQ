using RAFIQ.Application.DTOs.Course.Online;
using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Batch
{
    public class BatchModel
    {
        public string CourseTitle { get; set; }
        public string Description { get; set; }
        public ThumbnailSnapshot ThumbnailSnapshot { get; set; } //file with data
        public int Round { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public LocationSnapShot LocationSnapShot { get; set; }
        public double Price { get; set; }
        public BatchStatus BatchStatus { get; set; }
        public int Capacity { get; set; }
        public int MaxCapacity { get; set; }

        public int CourseCategoryId { get; set; }
        public string InstructorId { get; set; }
        //public ICollection<BatchSchedule> BatchSchedules { get; set; } = new HashSet<BatchSchedule>();
    }
}
