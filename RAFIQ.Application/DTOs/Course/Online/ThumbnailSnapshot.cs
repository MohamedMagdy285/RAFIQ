using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Course.Online
{
    public class ThumbnailSnapshot
    {
        public Stream Thumbnail { get; set; }
        public string Name { get; set; }
        public long Length { get; set; }
    }
}
