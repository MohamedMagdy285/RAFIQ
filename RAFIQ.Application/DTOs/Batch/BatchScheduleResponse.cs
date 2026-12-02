using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Batch
{
    public class BatchScheduleResponse
    {
        public int Id { get; set; }
        public DaysOfWeek Day { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }

        public int BatchId { get; set; }
    }
}
