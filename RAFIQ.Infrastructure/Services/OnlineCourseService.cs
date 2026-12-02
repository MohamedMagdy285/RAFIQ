using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Logging;
using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Course.Lesson;
using RAFIQ.Application.DTOs.Course.Online;
using RAFIQ.Application.DTOs.Course.Section;
using RAFIQ.Application.DTOs.Enroll;
using RAFIQ.Application.DTOs.Instructor;
using RAFIQ.Application.Persistence;
using RAFIQ.Application.Persistence.Specifications;
using RAFIQ.Application.Services;
using RAFIQ.Domain.Entities.CourseModule;
using RAFIQ.Domain.Entities.CourseModule.Online;
using RAFIQ.Domain.Entities.InstructorModule;
using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace RAFIQ.Infrastructure.Services
{
    public class OnlineCourseService : IOnlineCourseService
    {
        private readonly IUnitOfWork _rafiqUnitOfWork;
        private readonly IVideoStorageService _videoStorageService;
        private readonly IFileStorageService _fileStorageService;
        private readonly IValidator<VideoSnapshot> _vidValidator;
        private readonly IValidator<ThumbnailSnapshot> _thumbValidator;
        private readonly IMapper _mapper;
        private readonly ILogger<OnlineCourseService> _logger;

        public OnlineCourseService(IUnitOfWork rafiqUnitOfWork, IVideoStorageService videoStorageService, IFileStorageService fileStorageService,IValidator<VideoSnapshot> vidValidator, IValidator<ThumbnailSnapshot> thumbValidator, IMapper mapper,ILogger<OnlineCourseService> logger)
        {
            _rafiqUnitOfWork = rafiqUnitOfWork;
            _videoStorageService = videoStorageService;
            _fileStorageService = fileStorageService;
            _vidValidator = vidValidator;
            _thumbValidator = thumbValidator;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ServiceResult<OnlineCourseResponse>> GetOnlineCourseAsync(int id)
        {
            var spec = new OnlineCourseWithRelatedDataSpecifications(id);

            var course = await _rafiqUnitOfWork.Repository<OnlineCourse>().GetByIdWithSpecAsync(spec);

            if(course == null)
                return new ServiceResult<OnlineCourseResponse>() { Succeeded = false, Message = "Course not found." };

            var onlineCourse = _mapper.Map<OnlineCourse, OnlineCourseResponse>(course);

            return new ServiceResult<OnlineCourseResponse>(){ Succeeded = true, Data = onlineCourse };
        }

        public async Task<ServiceResult<IEnumerable<OnlineCourseResponse>>> GetAllOnlineCoursesAsync()
        {
            var spec = new OnlineCourseWithRelatedDataSpecifications();

            var courses = await _rafiqUnitOfWork.Repository<OnlineCourse>().GetAllWithSpecAsync(spec);

            if(!courses.Any())
                return new ServiceResult<IEnumerable<OnlineCourseResponse>>() { Succeeded = false, Message = "No courses found." };

            var onlineCourses = _mapper.Map<IEnumerable<OnlineCourse>, IEnumerable<OnlineCourseResponse>>(courses);

            return new ServiceResult<IEnumerable<OnlineCourseResponse>>(){ Succeeded = true, Data = onlineCourses };
        }

        public async Task<ServiceResult<OnlineCourseResponse>> AddOnlineCourseAsync(OnlineCourseModel model)
        {
            var validatorResult = await _thumbValidator.ValidateAsync(model.ThumbnailSnapshot);

            if (!validatorResult.IsValid)
                throw new ValidationException(validatorResult.Errors);

            var realCourseCategory = await _rafiqUnitOfWork.Repository<CourseCategory>().GetByIdAsync(model.CourseCategoryId);

            if (realCourseCategory is null || !realCourseCategory.IsActive)
                return new ServiceResult<OnlineCourseResponse>() { Succeeded = false, Message = "Selected Course Category is not available." };

            string? storageKey = null;

            try
            {
                storageKey = await _fileStorageService.UploadAsync(model.ThumbnailSnapshot.Thumbnail, "Thumbnails", model.ThumbnailSnapshot.Name, StorageType.Public);

                var newCourse = new OnlineCourse()
                {
                    Title = model.Title,
                    Description = model.Description,
                    OnlineCoursePrice = model.OnlineCoursePrice,
                    ThumbnailStorageKey = storageKey,
                    InstructorId = model.InstructorId,
                    CourseCategoryId = model.CourseCategoryId,
                };

                await _rafiqUnitOfWork.Repository<OnlineCourse>().AddAsync(newCourse);
                await _rafiqUnitOfWork.CompleteAsync();
                return new ServiceResult<OnlineCourseResponse> { Succeeded = true, Data = _mapper.Map<OnlineCourse, OnlineCourseResponse>(newCourse) };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create online course for Course Category {CourseCategory}", model.CourseCategoryId);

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
                return new ServiceResult<OnlineCourseResponse>() { Succeeded = false, Message = "Course creation failed." };
            }
        }

        public async Task<ServiceResult<SectionResponse>> AddSectionAsync(SectionModel model)
        {
            var realCourse = await _rafiqUnitOfWork.Repository<OnlineCourse>().GetByIdAsync(model.CourseId);

            if (realCourse == null)
                return new ServiceResult<SectionResponse>() { Succeeded = false, Message = "Course not found." };

            if (realCourse.InstructorId != model.InstructorId)
                return new ServiceResult<SectionResponse>() { Succeeded = false, Message = "You are not authorized to add sections to this course." };

            var section = new Section()
            {
                Title = model.Title,
                IsBonus = model.IsBonus,
                CourseId = model.CourseId,
            };

            await _rafiqUnitOfWork.Repository<Section>().AddAsync(section);
            await _rafiqUnitOfWork.CompleteAsync();

            return new ServiceResult<SectionResponse>() { Succeeded = true, Data = _mapper.Map<Section, SectionResponse>(section) };
        } 

        public async Task<ServiceResult<LessonResponse>> AddLessonAsync(LessonModel model)
        {
            var spec = new SectionWithRelatedDataSpecification(model.SectionId);

            var realSection = await _rafiqUnitOfWork.Repository<Section>().GetByIdWithSpecAsync(spec);

            if (realSection is null)
                return new ServiceResult<LessonResponse>() { Succeeded = false, Message = "Section not found." };

            if (realSection.Course.InstructorId != model.InstructorId)
                return new ServiceResult<LessonResponse>() { Succeeded = false, Message = "You are not authorized to add lessons to this section." };

            var validatorResult = await _vidValidator.ValidateAsync(model.VideoSnapshot);

            if (!validatorResult.IsValid)
                throw new ValidationException(validatorResult.Errors);

            // here calculate the duration of the video and set it to DurationInSeconds prop

            string? storageKey = null;

            try
            {
                storageKey = await _videoStorageService.UploadAsync(model.VideoSnapshot.Video, model.VideoSnapshot.ContentType, model.VideoSnapshot.Name);

                var lesson = new Lesson()
                {
                    Title = model.Title,
                    Description = model.Description,
                    VideoStorageKey = storageKey,
                    DurationInSeconds = 0,
                    SectionId = model.SectionId,
                };

                await _rafiqUnitOfWork.Repository<Lesson>().AddAsync(lesson);
                await _rafiqUnitOfWork.CompleteAsync();

                return new ServiceResult<LessonResponse>() { Succeeded = true, Data = _mapper.Map<Lesson, LessonResponse>(lesson) };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create Lesson");

                if (storageKey is not null)
                {
                    try
                    {
                        await _videoStorageService.DeleteAsync(storageKey);
                    }
                    catch (Exception cleanUpEx)
                    {
                        _logger.LogError(cleanUpEx, "Failed to delete Video. StorageKey: {storageKey}", storageKey);
                    }
                }
                return new ServiceResult<LessonResponse>() { Succeeded = false, Message = "Lesson creation failed." };
            }
            
        }

        public async Task<ServiceResult<string>> GetLessonVideoUrlAsync(int lessonId, string clientIp)
        {
            var lesson = await _rafiqUnitOfWork.Repository<Lesson>().GetByIdAsync(lessonId);

            if (lesson is null)
                return new ServiceResult<string>() { Succeeded = false, Message = "Lesson not found."};

            var videoUrl = await _videoStorageService.GenerateReadSasUrlAsync(lesson.VideoStorageKey, clientIp, expirationMinutes: 15);

            return new ServiceResult<string>()
            {
                Succeeded = true,
                Data = videoUrl
            };
        }

        public async Task<ServiceResult<OnlineEnrollmentResponse>> CreateOnlineEnrollmentAsync(OnlineEnrollmentModel model)
        {
            var course = await _rafiqUnitOfWork.Repository<OnlineCourse>().GetByIdAsync(model.CourseId);

            if (course is null)
                return new ServiceResult<OnlineEnrollmentResponse>() { Succeeded = false, Message = "Course is not found!" };

            if (course.OnlineCourseStatus == OnlineCourseStatus.NotAvailable)
                return new ServiceResult<OnlineEnrollmentResponse>() { Succeeded = false, Message = "Course is not available now." };

            var spec = new OnlineEnrollmentSpecifications(model.StudentId, model.CourseId);

            var existingEnrollment = await _rafiqUnitOfWork.Repository<Enrollment>().GetByIdWithSpecAsync(spec);

            if (existingEnrollment is not null)
            {
                if (existingEnrollment.EnrollmentStatus == EnrollmentStatus.Active)
                    return new ServiceResult<OnlineEnrollmentResponse>() { Succeeded = false, Message = "You are already enrolled!" };

                // Payment process here


                existingEnrollment.EnrollmentStatus = EnrollmentStatus.Active;

                await _rafiqUnitOfWork.CompleteAsync();
                return new ServiceResult<OnlineEnrollmentResponse>() { Succeeded = true, Message = "Your Enrollment Is Active Now :)", Data = _mapper.Map<Enrollment, OnlineEnrollmentResponse>(existingEnrollment) };
            }


            // Payment process here

            var onlineEnrollment = new Enrollment()
            {
                CourseId = model.CourseId,
                StudentId = model.StudentId,
                EnrollmentStatus = EnrollmentStatus.Active,
            };

            await _rafiqUnitOfWork.Repository<Enrollment>().AddAsync(onlineEnrollment);
            await _rafiqUnitOfWork.CompleteAsync();

            return new ServiceResult<OnlineEnrollmentResponse>() { Succeeded = true, Message = "Your Enrollment Is Active Now :)", Data = _mapper.Map<Enrollment, OnlineEnrollmentResponse>(onlineEnrollment) };

        }

        public async Task<ServiceResult<IEnumerable<OnlineEnrollmentResponse>>> GetAllOnlineEnrollmentsAsync()
        {
            var spec = new OnlineEnrollmentSpecifications();

            var enrollments = await _rafiqUnitOfWork.Repository<Enrollment>().GetAllWithSpecAsync(spec);

            if (!enrollments.Any())
                return new ServiceResult<IEnumerable<OnlineEnrollmentResponse>>() { Succeeded = false, Message = "No online enrollments found." };

            return new ServiceResult<IEnumerable<OnlineEnrollmentResponse>>() { Succeeded = true, Data = _mapper.Map<IEnumerable<Enrollment>, IEnumerable<OnlineEnrollmentResponse>>(enrollments) };
        }

    }
}
