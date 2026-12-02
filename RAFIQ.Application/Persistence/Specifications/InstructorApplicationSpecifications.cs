using RAFIQ.Domain.Entities.InstructorModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications
{
    public class InstructorApplicationSpecifications : BaseSpecification<InstructorApplication>
    {
        public InstructorApplicationSpecifications(string id):base(app => app.UserId == id)
        {
            
        }
    }
}
