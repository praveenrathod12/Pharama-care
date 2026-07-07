using PharmacyManagement.DTO;
using PharmacyManagement.Models;
using System.Threading.Tasks;

namespace PharmacyManagement.Interface
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(RegisterDTO model);
        Task<string?> LoginAsync(LoginDTO model);
        Task<string?> LoginAdminAsync(LoginDTO model);
        Task<User?> GetUserByEmailAsync(string email);
    }
}
