using LMS_SoulCode.Data;
using LMS_SoulCode.Features.UserPermissions.Models;
using LMS_SoulCode.Features.UserPermissions.Repositories;
using CreateRoleRequest = LMS_SoulCode.Features.UserPermissions.DTOs.CreateRoleRequest;
using System.Security;
using Microsoft.AspNetCore.Mvc;
using LMS_SoulCode.Features.UserPermissions.Models;
using LMS_SoulCode.Features.Auth.Models;
using LMS_SoulCode.Features.Common;
using StatusCodes =LMS_SoulCode.Features.Common.StatusCodes;
using Microsoft.EntityFrameworkCore;
using LMS_SoulCode.Features.UserPermissions.DTOs;

namespace LMS_SoulCode.Features.UserPermissions.Services
{
    public interface IRoleService
    {
        Task<ApiResponse<object>> GetAllAsync();
        Task<ApiResponse<Role>> GetByIdAsync(int id);
        Task<ApiResponse<object>> CreateAsync(CreateRoleRequest request);
        Task<ApiResponse<object>> UpdateAsync(int id, CreateRoleRequest request);
        Task<ApiResponse<object>> DeleteAsync(int id);
        Task<ApiResponse<object>> GetAllRolePermissionAsync();
        
    }
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _role;
        private readonly LmsDbContext _context;

        public RoleService(IRoleRepository roleRepo, LmsDbContext context)
        {
            _role = roleRepo;
            _context = context;
        }

        public async Task<ApiResponse<object>> GetAllAsync()
        {
            var roles = await _role.GetAllAsync();

            if (roles == null || !roles.Any())
                return ApiResponse<object>.Fail(Messages.NotFound, StatusCodes.NotFound);

            return ApiResponse<object>.Success(roles, Messages.Success);
        }
        public async Task<ApiResponse<object>> GetAllRolePermissionAsync()
        {
            var data = await _role.GetAllRolePermissionAsync();

            if (data == null || !data.Any())
                return ApiResponse<object>.Fail(Messages.NotFound, StatusCodes.NotFound);

            return ApiResponse<object>.Success(data, Messages.Success);
        }

        public async Task<ApiResponse<Role>> GetByIdAsync(int id)
        {
            var role = await _role.GetByIdAsync(id);

            if (role == null)
                return ApiResponse<Role>.Fail(Messages.NotFound, StatusCodes.NotFound);

            return ApiResponse<Role>.Success(role, Messages.Success);
        }
        public async Task<ApiResponse<object>> CreateAsync(CreateRoleRequest request)
        {
            var role = new Role
            {
                Name = request.RoleName
            };

            if (request.PermissionIds != null)
            {
                foreach (var pid in request.PermissionIds)
                {
                    role.RolePermissions.Add(
                        new RolePermission { PermissionId = pid }
                    );
                }
            }

            await _role.AddAsync(role);

            return ApiResponse<object>.Success([], Messages.Created);
        }


        public async Task<ApiResponse<object>> UpdateAsync(int id, CreateRoleRequest request)
        {
            var role = await _role.GetByIdAsync(id);

            if (role == null)
                return ApiResponse<object>.Fail(Messages.NotFound, StatusCodes.NotFound);

            var permissionIds = request.PermissionIds?
                .Distinct()
                .ToList();

            if (permissionIds != null && permissionIds.Any())
            {
                var count = await _context.Permissions
                    .CountAsync(p => permissionIds.Contains(p.Id));

                if (count != permissionIds.Count)
                {
                    return ApiResponse<object>.Fail(
                        "PermissionId is not found",
                        StatusCodes.BadRequest
                    );
                }
            }

            role.Name = request.RoleName;

            var existingPermissions = _context.RolePermissions
                .Where(rp => rp.RoleId == role.Id);

            _context.RolePermissions.RemoveRange(existingPermissions);

            if (permissionIds != null)
            {
                foreach (var pid in permissionIds)
                {
                    role.RolePermissions.Add(
                        new RolePermission
                        {
                            RoleId = role.Id,
                            PermissionId = pid
                        }
                    );
                }
            }

            await _role.UpdateAsync(role);

            return ApiResponse<object>.Success(null, Messages.Updated);
        }


        public async Task<ApiResponse<object>> DeleteAsync(int id)
        {
            var role = await _role.GetByIdAsync(id);

            if (role == null)
                return ApiResponse<object>.Fail(Messages.NotFound, StatusCodes.NotFound);

            await _role.DeleteAsync(role);

            return ApiResponse<object>.Success(null, Messages.Deleted);
        }

    }
}
