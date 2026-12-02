using RAFIQ.Domain.Entities.CourseModule.Offline;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications
{
    public class BatchWithRelatedDataSpecification : BaseSpecification<Batch>
    {
        public BatchWithRelatedDataSpecification(int id):base(batch => batch.Id == id)
        {
            AddInclude(batch => batch.BatchSchedules);
        }

        public BatchWithRelatedDataSpecification()
        {
            AddInclude(batch => batch.BatchSchedules);
        }
    }
}
