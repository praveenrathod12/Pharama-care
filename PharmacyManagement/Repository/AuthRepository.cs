using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using PharmacyManagement.Interface;
using PharmacyManagement.Models;
using PharmacyManagement.Data;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PharmacyManagement.Repository
{
    public class AuthRepository : IAuthRepository
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthRepository> _logger;
        private readonly ApplicationDbContext _context;

        public AuthRepository(
            UserManager<User> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration,
            ILogger<AuthRepository> logger,
            ApplicationDbContext context)
        {
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _roleManager = roleManager ?? throw new ArgumentNullException(nameof(roleManager));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<(bool IsSuccess, string Message)> RegisterAsync(User user, string password)
        {
            Console.WriteLine($"RegisterAsync Repository: Checking existing user for {user.Email}");
            var existingUser = await _userManager.FindByEmailAsync(user.Email);
            if (existingUser != null)
            {
                Console.WriteLine($"RegisterAsync Repository: Email {user.Email} already exists");
                return (false, "Email already exists.");
            }

            Console.WriteLine($"RegisterAsync Repository: Creating user {user.Email}");
            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                string errors = string.Join(", ", result.Errors.Select(e => e.Description));
                Console.WriteLine($"RegisterAsync Repository: User creation failed: {errors}");
                return (false, errors);
            }

            Console.WriteLine($"RegisterAsync Repository: User created successfully, checking role {user.Role}");
            var roleExists = await _roleManager.RoleExistsAsync(user.Role);
            Console.WriteLine($"RegisterAsync Repository: Role {user.Role} exists: {roleExists}");
            
            if (!roleExists)
            {
                Console.WriteLine($"RegisterAsync Repository: Creating role {user.Role}");
                var roleResult = await _roleManager.CreateAsync(new IdentityRole(user.Role));
                if (!roleResult.Succeeded)
                {
                    Console.WriteLine($"RegisterAsync Repository: Role creation failed");
                    return (false, "Failed to create role.");
                }
            }

            Console.WriteLine($"RegisterAsync Repository: Adding user to role {user.Role}");
            var addToRoleResult = await _userManager.AddToRoleAsync(user, user.Role);
            if (!addToRoleResult.Succeeded)
            {
                Console.WriteLine($"RegisterAsync Repository: Role assignment failed");
                return (false, "Failed to assign role.");
            }

            Console.WriteLine($"RegisterAsync Repository: Registration completed successfully");
            return (true, "User registered successfully.");
        }

        public async Task<string?> LoginAsync(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null || !await _userManager.CheckPasswordAsync(user, password))
            {
                return null;
            }

            if (!user.IsActive)
            {
                return null;
            }

            user.LastLoginDate = DateTime.UtcNow;
            _context.Entry(user).Property(u => u.LastLoginDate).IsModified = true;
            await _context.SaveChangesAsync();

            return await GenerateJwtTokenAsync(user);
        }

        private async Task<string> GenerateJwtTokenAsync(User user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.Role,user.Role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())

            };

            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(1),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = credentials
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}

