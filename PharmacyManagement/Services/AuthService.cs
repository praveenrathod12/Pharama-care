using PharmacyManagement.DTO;
using PharmacyManagement.Interface;
using PharmacyManagement.Models;
using AutoMapper;
using System.Threading.Tasks;

namespace PharmacyManagement.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly IMapper _mapper;

        public AuthService(IAuthRepository authRepository, IMapper mapper)
        {
            _authRepository = authRepository;
            _mapper = mapper;
        }

        public async Task<string> RegisterAsync(RegisterDTO model)
        {
            Console.WriteLine($"RegisterAsync: Starting registration for {model.Email}");
            
            var user = new User
            {
                Email = model.Email,
                UserName = model.Email,
                Role = "Doctor",
                IsActive = true,
                EmailConfirmed = true
            };
            
            Console.WriteLine($"RegisterAsync: User object created - Email: {user.Email}, Name: {user.UserName}, Role: {user.Role}");
            
            var (isSuccess, message) = await _authRepository.RegisterAsync(user, model.Password);
            Console.WriteLine($"RegisterAsync: Result - Success: {isSuccess}, Message: {message}");
            
            return isSuccess ? "User registered successfully." : $"Registration failed: {message}";
        }

        public async Task<string?> LoginAsync(LoginDTO model)
        {
            Console.WriteLine($"LoginAsync: Attempting login for {model.Email}");
            var token = await _authRepository.LoginAsync(model.Email, model.Password);
            Console.WriteLine($"LoginAsync: Token generated: {!string.IsNullOrEmpty(token)}");
            return token;
        }

        public async Task<string?> LoginAdminAsync(LoginDTO model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Email))
            {
                Console.WriteLine("LoginAdminAsync: Invalid model or email");
                return null;
            }

            var user = await _authRepository.GetUserByEmailAsync(model.Email);
            Console.WriteLine($"LoginAdminAsync: User found: {user != null}, Role: {user?.Role}, IsActive: {user?.IsActive}");
            
            if (user == null || !user.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("LoginAdminAsync: User not found or not admin");
                return null;
            }

            if (!user.IsActive)
            {
                Console.WriteLine("LoginAdminAsync: User not active");
                return null;
            }

            var token = await _authRepository.LoginAsync(model.Email, model.Password);
            Console.WriteLine($"LoginAdminAsync: Token generated: {!string.IsNullOrEmpty(token)}");
            return token;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _authRepository.GetUserByEmailAsync(email);
        }
    }
}