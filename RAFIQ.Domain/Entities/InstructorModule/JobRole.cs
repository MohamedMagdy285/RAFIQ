using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Domain.Entities.InstructorModule
{
    public class JobRole : BaseEntity
    {
        public string Name { get; set; }
        public bool IsActive { get; set; }
    }
}
