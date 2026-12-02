using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Batch;
using RAFIQ.Application.DTOs.Course.Online;
using RAFIQ.Application.DTOs.Enroll;
using RAFIQ.Application.Persistence;
using RAFIQ.Application.Persistence.Specifications;
using RAFIQ.Application.Services;
using RAFIQ.Domain.Entities.CourseModule;
using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Entities.CourseModule.Online;
using RAFIQ.Domain.Enums;
using RAFIQ.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Services
{
    public class BatchService : IBatchService
    {
        private readonly IUnitOfWork _rafiqUnitOfWork;
        private readonly UserManager<AppUser> _userManager;
        private readonly IFileStorageService _fileStorageService;
        private readonly IValidator<ThumbnailSnapshot> _thumbValidator;
        private readonly ILogger<BatchService> _logger;
        private readonly IMapper _mapper;

        public BatchService(IUnitOfWork rafiqUnitOfWork, UserManager<AppUser> userManager, IFileStorageService fileStorageService, IValidator<ThumbnailSnapshot> thumbValidator, ILogger<BatchService> logger, IMapper mapper)
        {
            _rafiqUnitOfWork = rafiqUnitOfWork;
            _userManager = userManager;
            _fileStorageService = fileStorageService;
            _thumbValidator = thumbValidator;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<ServiceResult<BatchResponse>> GetBatchAsync(int id)
        {
            var spec = new BatchWithRelatedDataSpecification(id);

            var batch = await _rafiqUnitOfWork.Repository<Batch>().GetByIdWithSpecAsync(spec);

            if (batch == null)
                return new ServiceResult<BatchResponse>() { Succeeded = false, Message = "Batch not found." };

            var mappedBatch = _mapper.Map<Batch, BatchResponse>(batch);

            return new ServiceResult<BatchResponse>(){ Succeeded = true, Data = mappedBatch };
        }

        public async Task<ServiceResult<IEnumerable<BatchResponse>>> GetBatchesWithSpecAsync(BatchSpecParams input)
        {
            var spec = new BatchWithSearchAndFilterationAndPaginationSpec(input);

            var Batches = await _rafiqUnitOfWork.Repository<Batch>().GetAllWithSpecAsync(spec);

            if (!Batches.Any())
                return new ServiceResult<IEnumerable<BatchResponse>>() { Succeeded = false, Message = "No batches found." };

            var mappedBatches = _mapper.Map<IEnumerable<Batch>, IEnumerable<BatchResponse>>(Batches);

            return new ServiceResult<IEnumerable<BatchResponse>>() { Succeeded = true, Data = mappedBatches };
        }

        public async Task<ServiceResult<IEnumerable<BatchResponse>>> GetAllBatchesAsync()
        {
            var spec = new BatchWithRelatedDataSpecification();

            var Batches = await _rafiqUnitOfWork.Repository<Batch>().GetAllWithSpecAsync(spec);

            if (!Batches.Any())
                return new ServiceResult<IEnumerable<BatchResponse>>() { Succeeded = false, Message = "No batches found." };

            var mappedBatches = _mapper.Map<IEnumerable<Batch>, IEnumerable<BatchResponse>>(Batches);

            return new ServiceResult<IEnumerable<BatchResponse>>(){ Succeeded = true, Data = mappedBatches };
        }

        public async Task<ServiceResult<BatchResponse>> AddBatchAsync(BatchModel model)
        {
            var realInstructor = _userManager.FindByIdAsync(model.InstructorId);

            if (realInstructor is null)
                return new ServiceResult<BatchResponse>() { Succeeded = false, Message = "Instructor is not found" };

            var validatorResult = await _thumbValidator.ValidateAsync(model.ThumbnailSnapshot);

            if (!validatorResult.IsValid)
                throw new ValidationException(validatorResult.Errors);

            var realCourseCategory = await _rafiqUnitOfWork.Repository<CourseCategory>().GetByIdAsync(model.CourseCategoryId);

            if (realCourseCategory is null || !realCourseCategory.IsActive)
                return new ServiceResult<BatchResponse>() { Succeeded = false, Message = "Selected Course Category is not available." };

            var spec = new BatchWithRoundSpecification(model.Round);

            var existingRound = await _rafiqUnitOfWork.Repository<Batch>().GetByIdWithSpecAsync(spec);

            if (existingRound is not null)
                return new ServiceResult<BatchResponse>() { Succeeded = false, Message = "Round is already exist." };

            string? storageKey = null;

            try
            {
                storageKey = await _fileStorageService.UploadAsync(model.ThumbnailSnapshot.Thumbnail, "Thumbnails", model.ThumbnailSnapshot.Name, StorageType.Public);


                var newBatch = new Batch()
                {
                    CourseTitle = model.CourseTitle,
                    MaxCapacity = model.MaxCapacity,
                    Capacity = model.Capacity,
                    CourseCategoryId = model.CourseCategoryId,
                    Price = model.Price,
                    Round = model.Round,
                    Description = model.Description,
                    StartDate = model.StartDate,
                    EndDate = model.EndDate,
                    InstructorId = model.InstructorId,
                    ThumbnailStorageKey = storageKey,
                    LocationSnapShot = model.LocationSnapShot,
                    BatchStatus = model.BatchStatus,
                };
               
                await _rafiqUnitOfWork.Repository<Batch>().AddAsync(newBatch);
                await _rafiqUnitOfWork.CompleteAsync();
                return new ServiceResult<BatchResponse> { Succeeded = true, Data = _mapper.Map<Batch, BatchResponse>(newBatch) };
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "Failed to create batch for Course Category {CourseCategory}", model.CourseCategoryId);

                if (storageKey is not null)
                {
                    try
                    {
                        await _fileStorageService.DeleteAsync(storageKey, "Thumbnails", StorageType.Public);
                    }
                    catch (Exception cleanUpEx)
                    {
                        _logger.LogError(cleanUpEx, "Failed to delete Thumbnail. StorageKey: {storageKey}", storageKey);
                    }
                }
                return new ServiceResult<BatchResponse>() { Succeeded = false, Message = "Batch creation failed." };
            }

        }

        public async Task<ServiceResult<BatchScheduleResponse>> AddBatchScheduleAsync(BatchScheduleModel model)
        {
            var realBatch = await _rafiqUnitOfWork.Repository<Batch>().GetByIdAsync(model.BatchId);

            if (realBatch is null)
                return new ServiceResult<BatchScheduleResponse>() { Succeeded = false, Message = "BatchSchedule is not found." };

            if (model.StartTime >= model.EndTime)
                return new ServiceResult<BatchScheduleResponse>() { Succeeded = false, Message = "Start time must be before end time." };

            var spec = new BatchScheduleConflictSpecification(model.BatchId, realBatch.InstructorId, realBatch.LocationSnapShot.LocationName, model.Day, model.StartTime, model.EndTime);

            var conflictingSchedules = await _rafiqUnitOfWork.Repository<BatchSchedule>().GetAllWithSpecAsync(spec);

            if (conflictingSchedules.Any())
                return new ServiceResult<BatchScheduleResponse>() { Succeeded = false, Message = "Schedule conflicts with an existing schedule." };

            var newBatchSchedule = new BatchSchedule
            {
                StartTime = model.StartTime,
                EndTime = model.EndTime,
                BatchId = model.BatchId,
                Day = model.Day
            };

            await _rafiqUnitOfWork.Repository<BatchSchedule>().AddAsync(newBatchSchedule);

            await _rafiqUnitOfWork.CompleteAsync();

            return new ServiceResult<BatchScheduleResponse> { Succeeded = true, Data = _mapper.Map<BatchSchedule, BatchScheduleResponse>(newBatchSchedule) };
        }

        public async Task<ServiceResult<BatchEnrollmentResponse>> CreateBatchEnrollmentAsync(BatchEnrollmentModel model)
        {
            var batch = await _rafiqUnitOfWork.Repository<Batch>().GetByIdAsync(model.BatchId);

            if (batch is null)
                return new ServiceResult<BatchEnrollmentResponse>() { Succeeded = false, Message = "Batch is not found!" };

            if (batch.BatchStatus == BatchStatus.NotAvailable)
                return new ServiceResult<BatchEnrollmentResponse>() { Succeeded = false, Message = "Batch is not available now." };

            var spec = new BatchEnrollmentSpecifications(model.StudentId, model.BatchId);

            var existingEnrollment = await _rafiqUnitOfWork.Repository<Enrollment>().GetByIdWithSpecAsync(spec);

            if (existingEnrollment is not null)
            {
                if (existingEnrollment.EnrollmentStatus == EnrollmentStatus.Active)
                    return new ServiceResult<BatchEnrollmentResponse>() { Succeeded = false, Message = "You are already enrolled!" };

                // Payment process here


                existingEnrollment.EnrollmentStatus = EnrollmentStatus.Active;

                await _rafiqUnitOfWork.CompleteAsync();
                return new ServiceResult<BatchEnrollmentResponse>() { Succeeded = true, Message = "Your Enrollment Is Active Now :)", Data = _mapper.Map<Enrollment, BatchEnrollmentResponse>(existingEnrollment) };
            }


            // Payment process here

            var batchEnrollment = new Enrollment()
            {
                BatchId = model.BatchId,
                StudentId = model.StudentId,
                EnrollmentStatus = EnrollmentStatus.Active,
            };

            await _rafiqUnitOfWork.Repository<Enrollment>().AddAsync(batchEnrollment);
            await _rafiqUnitOfWork.CompleteAsync();

            return new ServiceResult<BatchEnrollmentResponse>() { Succeeded = true, Message = "Your Enrollment Is Active Now :)", Data = _mapper.Map<Enrollment, BatchEnrollmentResponse>(batchEnrollment) };

        }

        public async Task<ServiceResult<IEnumerable<BatchEnrollmentResponse>>> GetAllBatchEnrollmentsAsync()
        {
            var spec = new BatchEnrollmentSpecifications();

            var enrollments = await _rafiqUnitOfWork.Repository<Enrollment>().GetAllWithSpecAsync(spec);

            if (!enrollments.Any())
                return new ServiceResult<IEnumerable<BatchEnrollmentResponse>>() { Succeeded = false, Message = "No batch enrollments found." };

            return new ServiceResult<IEnumerable<BatchEnrollmentResponse>>() { Succeeded = true, Data = _mapper.Map<IEnumerable<Enrollment>, IEnumerable<BatchEnrollmentResponse>>(enrollments) };
        }
    }
}
