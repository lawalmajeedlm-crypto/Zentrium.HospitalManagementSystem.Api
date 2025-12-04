using System.Collections.Generic;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User> GetUserByEmailAsync(string email);
        Task<User> GetUserByUsernameAsync(string username);
        Task<User> GetUserWithRolesAsync(int userId);
        Task<IEnumerable<User>> GetActiveUsersAsync();
        Task<IEnumerable<User>> SearchUsersAsync(string keyword);
        Task<bool> UserExistsAsync(string email);
        Task<bool> ValidateCredentialsAsync(string username, string password);
    }
}
