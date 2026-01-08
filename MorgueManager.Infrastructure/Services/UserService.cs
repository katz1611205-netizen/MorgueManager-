using Microsoft.EntityFrameworkCore;
using MorgueManager.Core.Common;
using MorgueManager.Core.Entities;
using MorgueManager.Core.Interfaces;
using MorgueManager.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MorgueManager.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly MorgueDbContext _context;

        public UserService(MorgueDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceResult<List<AppUser>>> GetAllUsersAsync()
        {
            try
            {
                var users = await _context.Users
                    .Where(u => u.IsActive)
                    .OrderBy(u => u.FullName)
                    .ToListAsync();

                return ServiceResult<List<AppUser>>.Ok(users);
            }
            catch (Exception ex)
            {
                return ServiceResult<List<AppUser>>.Fail($"L?i: {ex.Message}");
            }
        }

        public async Task<ServiceResult<AppUser>> GetUserByIdAsync(int id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                
                if (user == null)
                    return ServiceResult<AppUser>.Fail("Không tìm th?y ngu?i dùng");

                return ServiceResult<AppUser>.Ok(user);
            }
            catch (Exception ex)
            {
                return ServiceResult<AppUser>.Fail($"L?i: {ex.Message}");
            }
        }

        public async Task<ServiceResult<AppUser>> GetUserByUsernameAsync(string username)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Username == username);

                if (user == null)
                    return ServiceResult<AppUser>.Fail("Không tìm th?y ngu?i dùng");

                return ServiceResult<AppUser>.Ok(user);
            }
            catch (Exception ex)
            {
                return ServiceResult<AppUser>.Fail($"L?i: {ex.Message}");
            }
        }
    }
}
