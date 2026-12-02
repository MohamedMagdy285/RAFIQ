using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Domain.Entities.CourseModule.Offline
{
    public class BatchSchedule : BaseEntity
    {
        public DaysOfWeek Day { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        
        public int BatchId { get; set; }
        public Batch Batch { get; set; }
    }
}
