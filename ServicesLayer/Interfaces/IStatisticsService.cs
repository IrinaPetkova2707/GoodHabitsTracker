using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModelsLayer.Dashboard;

namespace ServicesLayer.Interfaces
{
    public interface IStatisticsService
    {
        Task<DashboardViewModel> GetUserDashboardAsync(string userId);
    }
}
