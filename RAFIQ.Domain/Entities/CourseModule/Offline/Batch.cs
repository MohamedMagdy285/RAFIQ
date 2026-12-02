using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Domain.Entities.CourseModule.Offline
{
    public class Batch : BaseEntity
    {
        public string CourseTitle { get; set; }
        public string Description { get; set; }
        public string ThumbnailStorageKey { get; set; }
        public int Round { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public LocationSnapShot LocationSnapShot { get; set; }
        public double Price { get; set; }
        public BatchStatus BatchStatus { get; set; } = BatchStatus.Available;
        public int Capacity { get; set; } = 0;
        public int MaxCapacity { get; set; } = 20;

        public int CourseCategoryId { get; set; }
        public string InstructorId { get; set; }
        public ICollection<BatchSchedule> BatchSchedules { get; set; } = new HashSet<BatchSchedule>();

    }
}
