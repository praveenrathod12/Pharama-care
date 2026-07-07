using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PharmacyManagement.Controllers
{
    [Route("api/admin")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        [HttpGet("dashboard")]
        public IActionResult GetAdminDashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            
            return Ok(new 
            { 
                Message = "Welcome to Admin Dashboard",
                UserId = userId,
                Email = userEmail,
                Role = "Admin"
            });
        }

        [HttpGet("users")]
        public IActionResult GetAllUsers()
        {
            return Ok(new { Message = "Admin can view all users", Data = "User list here" });
        }

        [HttpGet("reports")]
        public IActionResult GetReports()
        {
            return Ok(new { Message = "Admin reports", Data = "Reports data here" });
        }
    }
}