using RAFIQ.Domain.Entities.CourseModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications
{
    public class BatchEnrollmentSpecifications : BaseSpecification<Enrollment>
    {
        public BatchEnrollmentSpecifications(string stdId, int batchId) : base(enroll => (enroll.StudentId == stdId && enroll.BatchId == batchId))
        {

        }

        public BatchEnrollmentSpecifications():base(enroll => enroll.BatchId != null)
        {
            
        }
    }
}
