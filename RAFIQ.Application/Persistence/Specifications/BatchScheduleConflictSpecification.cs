using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications
{
    public class BatchScheduleConflictSpecification: BaseSpecification<BatchSchedule>
    {
        public BatchScheduleConflictSpecification(
            int batchId,
            string instructorId,
            string locationName,
            DaysOfWeek day,
            TimeOnly startTime,
            TimeOnly endTime)
            : base(schedule =>
                schedule.Day == day &&
                startTime < schedule.EndTime &&
                endTime > schedule.StartTime &&
                (
                    schedule.BatchId == batchId ||
                    schedule.Batch.InstructorId == instructorId ||
                    schedule.Batch.LocationSnapShot.LocationName == locationName
                ))
        {
        }
    }
}
