using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyManagement.DTO;
using PharmacyManagement.Interface;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Azure.Identity;

namespace PharmacyManagement.Controllers
{
    [Route("api/authentication")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpGet("test")]
        [AllowAnonymous]
        public IActionResult Test()
        {
            return Ok(new { Message = "API is working", Timestamp = DateTime.Now });
        }





        [HttpPost("register_user")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterDTO model)
        {
            try
            {
                _logger.LogInformation("Register endpoint called");
                
                if (model == null)
                {
                    _logger.LogWarning("Model is null");
                    return BadRequest(new { Status = "Error", Message = "Request body is empty" });
                }
                
                _logger.LogInformation("Model received - Email: {Email}, Name: {Name}, HasPassword: {HasPassword}", 
                    model.Email, model.Name, !string.IsNullOrEmpty(model.Password));
                
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    _logger.LogWarning("Validation errors: {Errors}", string.Join(", ", errors));
                    return BadRequest(new { Status = "Validation Failed", Errors = errors });
                }

                var result = await _authService.RegisterAsync(model);
                _logger.LogInformation("Service result: {Result}", result);

                if (result.Contains("successfully", StringComparison.OrdinalIgnoreCase))
                {
                    return Ok(new { Status = "Success", Message = result });
                }
                else
                {
                    return BadRequest(new { Status = "Failed", Message = result });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in registration");
                return StatusCode(500, new { Status = "Error", Message = ex.Message });
            }
        }

        [HttpPost("login_user")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDTO model)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Login endpoint called with invalid model state for email: {Email}", model?.Email);
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Attempting login for email: {Email}", model?.Email);

            var token = await _authService.LoginAsync(model);
            if (string.IsNullOrEmpty(token))
            {
                _logger.LogWarning("Login failed for email {Email} (Invalid credentials or inactive account).", model.Email);
                return Unauthorized(new { Status = "Access Denied", Reason = "Authentication failed. Please check login details or account status." });
            }

            _logger.LogInformation("Login successful for email: {Email}", model.Email);
            return Ok(new { Token = token, Status = "Login successful." });
        }

        [HttpGet("user")]
        [Authorize]
        public IActionResult GetUser()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            _logger.LogInformation("Fetching user info for authenticated user ID: {UserId}", userId);

            if (userId == null)
            {
                _logger.LogError("GetUser called but user ID claim (sub) is missing from token.");
                return Unauthorized();
            }
            //var userName = User.Identity?.Name;
            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            return Ok(new { Status = "Authorized Access", UserId = userId, Email = userEmail, Role = userRole });
        }
        [HttpPost("login_admin")]
        [AllowAnonymous]
        public async Task<IActionResult> AdminLogin([FromBody] LoginDTO model)
        {
            if (model == null)
            {
                _logger.LogWarning("Admin login called with null model");
                return BadRequest(new { Status = "Error", Reason = "Request body is required" });
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Admin login called with invalid model state for email: {Email}", model?.Email);
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return BadRequest(new { Status = "Validation Error", Errors = errors });
            }

            _logger.LogInformation("Attempting admin login for email: {Email}", model?.Email);

            try
            {
                var token = await _authService.LoginAdminAsync(model);
                if (string.IsNullOrEmpty(token))
                {
                    _logger.LogWarning("Admin login failed for email {Email} - Invalid credentials or not admin", model.Email);
                    return Unauthorized(new { Status = "Access Denied", Reason = "Invalid email or password, or user is not an admin." });
                }

                _logger.LogInformation("Admin login successful for email: {Email}", model.Email);
                return Ok(new { Token = token, Status = "Admin login successful.", UserType = "Admin" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during admin login for email: {Email}", model.Email);
                return StatusCode(500, new { Status = "Error", Reason = "Internal server error during login.", Details = ex.Message });
            }
        }

        [HttpGet("check-admin/{email}")]
        [AllowAnonymous]
        public async Task<IActionResult> CheckAdmin(string email)
        {
            try
            {
                var user = await _authService.GetUserByEmailAsync(email);
                if (user == null)
                {
                    return Ok(new { Exists = false, Message = "User not found" });
                }
                
                return Ok(new { 
                    Exists = true, 
                    Email = user.Email, 
                    Role = user.Role, 
                    IsActive = user.IsActive,
                    IsAdmin = user.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking admin status for email: {Email}", email);
                return StatusCode(500, new { Error = ex.Message });
            }
        }
    }
}
    