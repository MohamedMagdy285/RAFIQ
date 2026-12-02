using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Batch;
using RAFIQ.Application.DTOs.Enroll;
using RAFIQ.Application.Persistence.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Services
{
    public interface IBatchService
    {
        Task<ServiceResult<BatchResponse>> GetBatchAsync(int id);
        Task<ServiceResult<IEnumerable<BatchResponse>>> GetAllBatchesAsync();
        Task<ServiceResult<BatchResponse>> AddBatchAsync(BatchModel model);
        Task<ServiceResult<BatchScheduleResponse>> AddBatchScheduleAsync(BatchScheduleModel model);
        Task<ServiceResult<BatchEnrollmentResponse>> CreateBatchEnrollmentAsync(BatchEnrollmentModel model);
        Task<ServiceResult<IEnumerable<BatchEnrollmentResponse>>> GetAllBatchEnrollmentsAsync();
        Task<ServiceResult<IEnumerable<BatchResponse>>> GetBatchesWithSpecAsync(BatchSpecParams input);
    }
}
