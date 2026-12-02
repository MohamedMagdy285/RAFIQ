using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Instructor
{
    public class ApplicationResumeResponse
    {
        public Stream Resume { get; set; }
        public string ContentType { get; set; }
    }
}
