using FluentValidation;
using RAFIQ.Application.DTOs.Course.Online;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.FluentValidation
{

    public class ThumbnailValidator : AbstractValidator<ThumbnailSnapshot>
    {
        private static readonly string[] AllowedExtensions =
        {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
        };

        public ThumbnailValidator()
        {
            RuleFor(thumb => thumb.Thumbnail)
                .NotNull()
                .WithMessage("Course thumbnail is required.");

            RuleFor(thumb => thumb.Name)
                .Must(thumbName => AllowedExtensions.Contains(Path.GetExtension(thumbName).ToLowerInvariant()))
                .WithMessage("Only JPG, JPEG, PNG, and WEBP images are allowed.");

            RuleFor(thumb => thumb.Length)
                .GreaterThan(0)
                .LessThanOrEqualTo(5 * 1024 * 1024)
                .WithMessage("Image size must not exceed 5 MB.");
        }
    }

}
