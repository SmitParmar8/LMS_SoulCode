using LMS_SoulCode.Data;
using LMS_SoulCode.Features.UserPermissions.DTOs;
using LMS_SoulCode.Features.UserPermissions.Models;
using Microsoft.EntityFrameworkCore;

namespace LMS_SoulCode.Features.UserPermissions.Repositories
{
    public class UserRoleRepository : IUserRoleRepository
    {
        private readonly LmsDbContext _context;

        public UserRoleRepository(LmsDbContext context)
            => _context = context;

        public async Task AssignRoleAsync(int userId, int roleId)
        {
            var userRole = new UserRole
            {
                UserId = userId,
                RoleId = roleId
            };

            _context.UserRoles.Add(userRole);
            await _context.SaveChangesAsync();
        }


        public async Task RemoveRoleAsync(int userId, int roleId)
        {
            var userRole = await _context.UserRoles
                .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId);

            if (userRole == null)
                return; // service already validates

            _context.UserRoles.Remove(userRole);
            await _context.SaveChangesAsync();
        }


        public async Task<IEnumerable<object>> GetUserRolesAsync(int userId)
            => await _context.UserRoles
                .Where(ur => ur.UserId == userId)
                 .Select(ur => ur.Role.Name)
                .ToListAsync();
        public async Task<IEnumerable<UserRoleDto>> GetAllUserRolesAsync()
          => await _context.UserRoles
              .Select(ur => new UserRoleDto
              {
                  RoleName = ur.Role.Name,
                  UserName = ur.User.UserName
              })
              .ToListAsync();

        public async Task<bool> UserHasPermission(int userId, string key)
        {
            return await _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .SelectMany(ur => ur.Role.RolePermissions)
                .AnyAsync(rp => rp.Permission.Name == key);
        }

        public async Task<bool> UserExistsAsync(int userId)
             => await _context.Users.AnyAsync(u => u.Id == userId);

        public async Task<bool> RoleExistsAsync(int roleId)
            => await _context.Roles.AnyAsync(r => r.Id == roleId);

        public async Task<bool> IsRoleAssignedAsync(int userId, int roleId)
            => await _context.UserRoles
                .AnyAsync(ur => ur.UserId == userId && ur.RoleId == roleId);


    }


}
