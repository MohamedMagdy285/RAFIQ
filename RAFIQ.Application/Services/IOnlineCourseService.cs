using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Course.Lesson;
using RAFIQ.Application.DTOs.Course.Online;
using RAFIQ.Application.DTOs.Course.Section;
using RAFIQ.Application.DTOs.Enroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Services
{
    public interface IOnlineCourseService
    {
        Task<ServiceResult<OnlineCourseResponse>> AddOnlineCourseAsync(OnlineCourseModel model);
        Task<ServiceResult<OnlineCourseResponse>> GetOnlineCourseAsync(int id);
        Task<ServiceResult<IEnumerable<OnlineCourseResponse>>> GetAllOnlineCoursesAsync();
        Task<ServiceResult<SectionResponse>> AddSectionAsync(SectionModel model);
        Task<ServiceResult<LessonResponse>> AddLessonAsync(LessonModel model);
        Task<ServiceResult<string>> GetLessonVideoUrlAsync(int lessonId, string clientIp);
        Task<ServiceResult<OnlineEnrollmentResponse>> CreateOnlineEnrollmentAsync(OnlineEnrollmentModel model);
        Task<ServiceResult<IEnumerable<OnlineEnrollmentResponse>>> GetAllOnlineEnrollmentsAsync();
    }
}
