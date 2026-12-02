using RAFIQ.Application.DTOs.Dashboards;
using RAFIQ.Application.DTOs.NewFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Services
{
    public interface IDashboardService
    {
        Task<AdminDashboard> GetAdminDashboardAsync(string userId);
    }
}
