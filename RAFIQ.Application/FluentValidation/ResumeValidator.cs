using FluentValidation;
using RAFIQ.Application.DTOs.Instructor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.FluentValidation
{
    public class ResumeValidator : AbstractValidator<ResumeSnapshot>
    {
        public ResumeValidator()
        {
            RuleFor(r => r.Resume)
           .NotNull()
           .WithMessage("Resume is required.");

            RuleFor(rn => rn.Name)
                .Must(resumeName => Path.GetExtension(resumeName).ToLowerInvariant() == ".pdf")
                .WithMessage("Only PDF files are allowed.");

            RuleFor(rl => rl.Length)
                .GreaterThan(0)
                .LessThanOrEqualTo(5 * 1024 * 1024)
                .WithMessage("File size must not exceed 5 MB.");
        }
    }
}
