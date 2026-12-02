using AutoMapper;
using RAFIQ.Application.DTOs.Batch;
using RAFIQ.Application.DTOs.Course.Lesson;
using RAFIQ.Application.DTOs.Course.Online;
using RAFIQ.Application.DTOs.Course.Section;
using RAFIQ.Application.DTOs.Enroll;
using RAFIQ.Application.DTOs.Instructor;
using RAFIQ.Domain.Entities.CourseModule;
using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Entities.CourseModule.Online;
using RAFIQ.Domain.Entities.InstructorModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Helpers
{
    public class MappingProfiles :  Profile
    {
        public MappingProfiles()
        {
            CreateMap<OnlineCourse, OnlineCourseResponse>()
           .ForMember(dest => dest.Thumbnail, opt => opt.MapFrom<OnlineCourseThumbnailUrlResolver>());

            CreateMap<Section, SectionResponse>();

            CreateMap<Lesson, LessonResponse>();

            CreateMap<Enrollment, OnlineEnrollmentResponse>();

            CreateMap<Batch, BatchResponse>()
           .ForMember(dest => dest.Thumbnail, opt => opt.MapFrom<BatchThumbnailUrlResolver>())
           .ForMember(dest => dest.LocationName, opt => opt.MapFrom(src => src.LocationSnapShot.LocationName))
           .ForMember(dest => dest.GoogleMapsURL, opt => opt.MapFrom(src => src.LocationSnapShot.GoogleMapsURL));

            CreateMap<BatchSchedule, BatchScheduleResponse>();

            CreateMap<Enrollment, BatchEnrollmentResponse>();

            CreateMap<InstructorApplication, ApplicationResponse>()
                .ForMember(dest => dest.ResumeURL, opt => opt.MapFrom(src => $"/api/InstructorApplications/{src.Id}/resume"))
                .ForMember(dest => dest.JobRole, opt => opt.MapFrom(src => src.JobRole.Name))
                .ForMember(dest => dest.InstructorId, opt => opt.MapFrom(src => src.UserId));
        }
    }
}
