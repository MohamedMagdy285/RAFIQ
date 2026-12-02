using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RAFIQ.APIs.DTOs;
using RAFIQ.APIs.Errors;
using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Instructor;
using RAFIQ.Application.Services;
using RAFIQ.Domain.Enums;
using RAFIQ.Infrastructure.Services;
using System.Security.Claims;

namespace RAFIQ.APIs.Controllers
{
    public class InstructorApplicationController : ApisControllerBase
    {
        private readonly IInstructorApplicationService _applicationService;

        public InstructorApplicationController(IInstructorApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        [HttpPost("apply")]
        [Authorize]
        public async Task<ActionResult> Apply([FromForm] InstructorApplicationDTO application)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var newApp = new InstructorApplicationModel()
            {
                UserId = userId,
                ResumeSnapshot = new ResumeSnapshot() { Resume = application.Resume.OpenReadStream(), Name = application.Resume.FileName, Length = application.Resume.Length },
                WorkPreference = application.WorkPreference,
                JobRoleId = application.JobRoleId,
            };

            var result = await _applicationService.CreateInstructorApplicationAsync(newApp);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));


            return Created();
        }

        [HttpPost("acceptance")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> AcceptanceApplication([FromForm] AcceptanceApplicationDTO application)
        {
            var result = await _applicationService.AcceptanceInstructorApplicationAsync(application.Id, application.ApplicationStauts);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok();
        }

        [HttpGet("applications")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<ApplicationResponse>>> GetAllInstructorApplications(int id)
        {
            var result = await _applicationService.GetAllInstructorApplicationsAsync();

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Data);
        }

        [HttpGet("application")]
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<ActionResult<ApplicationResponse>> GetInstructorApplication(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _applicationService.GetInstructorApplicationAsync(id, userId);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Data);
        }

        [HttpGet("{id:int}/resume")]
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<ActionResult> GetResume(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _applicationService.GetInstructorApplicationResumeAsync(id, userId);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return File(result.Data.Resume, result.Data.ContentType, "resume.pdf");
        }

    }
}
