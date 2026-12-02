using Azure.Identity;
using Azure.Storage.Blobs;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using RAFIQ.APIs.Errors;
using RAFIQ.Application.FluentValidation;
using RAFIQ.Application.Helpers;
using RAFIQ.Application.Persistence;
using RAFIQ.Application.Services;
using RAFIQ.Infrastructure.Persistence;
using RAFIQ.Infrastructure.Services;

namespace RAFIQ.APIs.Extentions
{
    public static class ApplicationServicesExtension
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IDashboardService, DashboardService>();

            services.AddScoped<IInstructorApplicationService, InstructorApplicationService>();

            services.AddScoped<IBatchService, BatchService>();

            services.AddScoped<IOnlineCourseService, OnlineCourseService>();

            services.AddScoped<IUnitOfWork, RafiqContextUnitOfWork>();

            services.AddTransient<OnlineCourseThumbnailUrlResolver>();

            services.AddTransient<BatchThumbnailUrlResolver>();

            services.AddAutoMapper(cfg => { }, typeof(MappingProfiles).Assembly);

            // Regiter Validators
            services.AddValidatorsFromAssembly(typeof(ResumeValidator).Assembly);

            // Configure API Validation Error Response
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = (actionContext) =>
                {
                    var errors = actionContext.ModelState.Where(model => model.Value.Errors.Any())
                                            .SelectMany(model => model.Value.Errors)
                                            .Select(E => E.ErrorMessage)
                                            .ToList();

                    var ValidationErrorResponse = new ApiValidationResponse()
                    {
                        Errors = errors
                    };

                    return new BadRequestObjectResult(ValidationErrorResponse);
                };
            });

            return services;
        }
    }
}
