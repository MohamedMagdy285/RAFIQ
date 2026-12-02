using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RAFIQ.Application.DTOs.NewFolder;
using RAFIQ.Application.Services;
using System.Security.Claims;

namespace RAFIQ.APIs.Controllers
{
    public class DashboardController : ApisControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AdminDashboard>> AdminDashboard()
        {
            var userId =  User.FindFirstValue(ClaimTypes.NameIdentifier);

            var dashboard =  await _dashboardService.GetAdminDashboardAsync(userId);

            return Ok(dashboard);
        }
    }
}
