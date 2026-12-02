using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RAFIQ.Application.DTOs.Enroll;
using RAFIQ.Application.DTOs.Instructor;
using RAFIQ.Application.DTOs.NewFolder;
using RAFIQ.Application.Persistence;
using RAFIQ.Application.Persistence.Specifications;
using RAFIQ.Application.Services;
using RAFIQ.Domain.Entities.CourseModule;
using RAFIQ.Domain.Entities.CourseModule.Online;
using RAFIQ.Domain.Entities.InstructorModule;
using RAFIQ.Domain.Enums;
using RAFIQ.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _rafiqUnitOfWork;
        private readonly IMapper _mapper;
        private readonly UserManager<AppUser> _userManager;

        public DashboardService(IUnitOfWork rafiqUnitOfWork, IMapper mapper, UserManager<AppUser> userManager)
        {
            _rafiqUnitOfWork = rafiqUnitOfWork;
            _mapper = mapper;
            _userManager = userManager;
        }
        public async Task<AdminDashboard> GetAdminDashboardAsync(string userId)
        {
            var applications = await _rafiqUnitOfWork.Repository<InstructorApplication>().GetAllAsync();

            var applicationPending = applications.Where(app => app.ApplicationStauts == ApplicationStauts.Pending);

            var onlineSpec = new OnlineEnrollmentSpecifications();

            var onlineEnrollments = await _rafiqUnitOfWork.Repository<Enrollment>().GetAllWithSpecAsync(onlineSpec);

            var batchSpec = new BatchEnrollmentSpecifications();

            var batchEnrollments = await _rafiqUnitOfWork.Repository<Enrollment>().GetAllWithSpecAsync(batchSpec);

            var users = await _userManager.Users.ToListAsync();

            var user = await _userManager.FindByIdAsync(userId);

            var dashboard = new AdminDashboard
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Applications = _mapper.Map<IEnumerable<InstructorApplication>, IEnumerable<ApplicationResponse>>(applications),
                TotalPendingApplication = applicationPending?.Count() ?? 0,
                TotalOnlineEnrollment = onlineEnrollments?.Count() ?? 0,
                TotalBatchEnrollment = batchEnrollments?.Count() ?? 0,
                TotalUsers = users.Count(),
            };
            return dashboard;
        }
    }
}
