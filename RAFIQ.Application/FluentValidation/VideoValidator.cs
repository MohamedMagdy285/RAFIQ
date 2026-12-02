using FluentValidation;
using RAFIQ.Application.DTOs.Course.Lesson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.FluentValidation
{
    public class VideoValidator : AbstractValidator<VideoSnapshot>
    {
        public VideoValidator()
        {
            RuleFor(vid => vid.Video)
                .NotNull()
                .WithMessage("Video is required.");

            RuleFor(vn => vn.Name)
                .Must(vidName => Path.GetExtension(vidName).ToLowerInvariant() == ".mp4")
                .WithMessage("Only MP4 videos are allowed.");

            RuleFor(vl => vl.Length)
                .GreaterThan(0)
                .LessThanOrEqualTo(20 * 1024 * 1024)
                .WithMessage("Video size must not exceed 20 MB.");
        }
    }
}
