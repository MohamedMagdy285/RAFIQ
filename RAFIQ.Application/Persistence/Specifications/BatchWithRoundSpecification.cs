using RAFIQ.Domain.Entities.CourseModule.Offline;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications
{
    public class BatchWithRoundSpecification : BaseSpecification<Batch>
    {
        public BatchWithRoundSpecification(int round):base(batch => batch.Round == round)
        {
            
        }
    }
}
