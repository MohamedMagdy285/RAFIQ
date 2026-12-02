using RAFIQ.Domain.Enums;

namespace RAFIQ.APIs.DTOs
{
    public class BatchScheduleDTO
    {
        public DaysOfWeek Day { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }

        public int BatchId { get; set; }
    }
}
