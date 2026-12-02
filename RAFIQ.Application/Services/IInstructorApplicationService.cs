using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Instructor;
using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Services
{
    public interface IInstructorApplicationService
    {
        Task<ServiceResult<ApplicationResponse>> CreateInstructorApplicationAsync(InstructorApplicationModel application);

        Task<ServiceResult<ApplicationResponse>> AcceptanceInstructorApplicationAsync(int id, ApplicationStauts status);

        Task<ServiceResult<IEnumerable<ApplicationResponse>>> GetAllInstructorApplicationsAsync();

        Task<ServiceResult<ApplicationResponse>> GetInstructorApplicationAsync(int id, string InstructorId);

        Task<ServiceResult<ApplicationResumeResponse>> GetInstructorApplicationResumeAsync(int id, string InstructorId);

    }
}
