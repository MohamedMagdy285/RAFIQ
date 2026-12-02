using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RAFIQ.APIs.DTOs;
using RAFIQ.APIs.Errors;
using RAFIQ.Application.DTOs.Course.Lesson;
using RAFIQ.Application.DTOs.Course.Online;
using RAFIQ.Application.DTOs.Course.Section;
using RAFIQ.Application.DTOs.Enroll;
using RAFIQ.Application.Services;
using RAFIQ.Infrastructure.Services;
using System.Security.Claims;

namespace RAFIQ.APIs.Controllers
{
    public class OnlineCourseController : ApisControllerBase
    {
        private readonly IOnlineCourseService _courseService;

        public OnlineCourseController(IOnlineCourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet("courses")]
        public async Task<ActionResult<IEnumerable<OnlineCourseResponse>>> GetAllCourses()
        {
            var result = await _courseService.GetAllOnlineCoursesAsync();

            if (!result.Succeeded)
                return NotFound(new ApiResponse(404, result.Message));

            return Ok(result.Data);
        }

        [HttpGet("course/{id:int}")]
        public async Task<ActionResult<OnlineCourseResponse>> GetCourse(int id)
        {
            var result = await _courseService.GetOnlineCourseAsync(id);

            if (!result.Succeeded)
                return NotFound(new ApiResponse(404, result.Message));

            return Ok(result.Data);
        }

        [HttpPost("course")]
        [Authorize(Roles = "Instructor")]
        public async Task<ActionResult<OnlineCourseResponse>> AddCourse([FromForm] OnlineCourseDTO course)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var newCourse = new OnlineCourseModel()
            {
                InstructorId = userId,
                Title = course.Title,
                Description = course.Description,
                OnlineCoursePrice = course.OnlineCoursePrice,
                ThumbnailSnapshot = new ThumbnailSnapshot() { Thumbnail = course.Thumbnail.OpenReadStream(), Name = course.Thumbnail.FileName, Length = course.Thumbnail.Length },
                CourseCategoryId = course.CourseCategoryId
            };

            var result = await _courseService.AddOnlineCourseAsync(newCourse);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Data);
        }
     
        [HttpPost("section")]
        [Authorize(Roles = "Instructor")]
        public async Task<ActionResult<SectionResponse>> AddSection(SectionDTO section)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var newSection = new SectionModel()
            {
                Title = section.Title,
                CourseId = section.CourseId,
                InstructorId = userId
            };

            var result = await _courseService.AddSectionAsync(newSection);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Data);
        }
        
        [HttpPost("lesson")]
        [Authorize(Roles = "Instructor")]
        public async Task<ActionResult<LessonResponse>> AddLesson([FromForm] LessonDTO lesson)
        {
            var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var newlesson = new LessonModel()
            {
                Title = lesson.Title,
                Description = lesson.Description,
                VideoSnapshot = new VideoSnapshot() { Video = lesson.Video.OpenReadStream(), Name = lesson.Video.FileName, ContentType = lesson.Video.ContentType, Length = lesson.Video.Length },
                //DurationInSeconds = lesson.DurationInSeconds,
                SectionId = lesson.SectionId,
                InstructorId = UserId,
            };

            var result = await _courseService.AddLessonAsync(newlesson);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Data);
        }

        [HttpGet("lessons/{lessonId:int}/video")]
        [Authorize]
        public async Task<ActionResult<string>> GetLessonVideo(int lessonId)
        {
            var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString();

            if (clientIp is null)
                return BadRequest(new ApiResponse(400, "Unable to determine client IP address."));

            var result = await _courseService.GetLessonVideoUrlAsync(lessonId, clientIp);

            if (!result.Succeeded)
                return NotFound(result);

            return Ok(result.Data);
        }

        [HttpPost("online-enrollment")]
        [Authorize(Roles = "Student")]
        public async Task<ActionResult<OnlineEnrollmentResponse>> OnlineEnrollment(int courseId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var onlineEnrollmentModel = new OnlineEnrollmentModel()
            {
                StudentId = userId,
                CourseId = courseId,
            };

           var result = await _courseService.CreateOnlineEnrollmentAsync(onlineEnrollmentModel);

            if(!result.Succeeded)
                return BadRequest(new ApiResponse(400,result.Message));

            return Ok(result.Data);

        }

        [HttpGet("online-enrollments")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<OnlineEnrollmentResponse>>> GetOnlineEnrollments()
        {
            var result = await _courseService.GetAllOnlineEnrollmentsAsync();

            if (!result.Succeeded)
                return NotFound(new ApiResponse(404, result.Message));

            return Ok(result.Data);
        }
    }
}
