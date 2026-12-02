using RAFIQ.Domain.Entities.CourseModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications
{
    public class OnlineEnrollmentSpecifications : BaseSpecification<Enrollment>
    {
        public OnlineEnrollmentSpecifications(string stdId, int crsId):base(enroll => (enroll.StudentId == stdId && enroll.CourseId == crsId))
        {
            
        }

        public OnlineEnrollmentSpecifications(): base(enroll => enroll.CourseId != null)
        {
            
        }
    }
}
