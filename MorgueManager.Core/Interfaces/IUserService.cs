using MorgueManager.Core.Common;
using MorgueManager.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MorgueManager.Core.Interfaces
{
    public interface IUserService
    {
        Task<ServiceResult<List<AppUser>>> GetAllUsersAsync();
        Task<ServiceResult<AppUser>> GetUserByIdAsync(int id);
        Task<ServiceResult<AppUser>> GetUserByUsernameAsync(string username);
    }
}
