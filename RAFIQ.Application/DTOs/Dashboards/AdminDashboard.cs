using RAFIQ.Application.DTOs.Auth;
using RAFIQ.Application.DTOs.Dashboards;
using RAFIQ.Application.DTOs.Enroll;
using RAFIQ.Application.DTOs.Instructor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.NewFolder
{
    public class AdminDashboard : BaseInfo
    {
        public IEnumerable<ApplicationResponse> Applications { get; set; } = new HashSet<ApplicationResponse>();
        public int TotalPendingApplication { get; set; }
        public int TotalUsers { get; set; }
        public int TotalOnlineEnrollment { get; set; }
        public int TotalBatchEnrollment { get; set; }
    }
}
