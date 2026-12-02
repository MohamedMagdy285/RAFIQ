using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Course.Lesson
{
    public class VideoSnapshot
    {
        public Stream Video { get; set; }
        public string Name { get; set; }
        public string ContentType { get; set; }
        public long Length { get; set; }
    }
}
