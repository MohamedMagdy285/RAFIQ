using AutoMapper;
using Microsoft.Extensions.Options;
using RAFIQ.Application.Configurations;
using RAFIQ.Application.DTOs.Batch;
using RAFIQ.Application.DTOs.Course.Online;
using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Entities.CourseModule.Online;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Helpers
{
    public class BatchThumbnailUrlResolver : IValueResolver<Batch, BatchResponse, string>
    {
        private readonly IOptions<ThumbnailOptions> _options;

        public BatchThumbnailUrlResolver(IOptions<ThumbnailOptions> options)
        {
            _options = options;
        }
        public string Resolve(Batch source, BatchResponse destination, string destMember, ResolutionContext context)
        {
            return $"{_options.Value.BaseUrl}{source.ThumbnailStorageKey}";
        }
    }
}
