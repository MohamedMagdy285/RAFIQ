using RAFIQ.Domain.Entities.CourseModule.Online;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications
{
    public class SectionWithRelatedDataSpecification : BaseSpecification<Section>
    {
        public SectionWithRelatedDataSpecification(int id):base(section => section.Id == id)
        {
            AddInclude(section => section.Course);
        }
    }
}
