using EmployeeLeaveManagementAPI.Facades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagementAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardFacade _dashboardFacade;

        public DashboardController(
            IDashboardFacade dashboardFacade)
        {
            _dashboardFacade = dashboardFacade;
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            var result =
                await _dashboardFacade.GetDashboardAsync();

            return Ok(result);
        }
    }
}