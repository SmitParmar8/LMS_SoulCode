using LMS_SoulCode.Features.Common;
using StatusCodes = LMS_SoulCode.Features.Common.StatusCodes;
using LMS_SoulCode.Features.UserPermissions.Models;
using LMS_SoulCode.Features.UserPermissions.Repositories;
using LMS_SoulCode.Features.UserPermissions.DTOs;

namespace LMS_SoulCode.Features.UserPermissions.Services
{
    public interface IUserRoleService
    {
        Task <ApiResponse<int>>AssignRoleAsync(int userId, int roleId);
        Task<ApiResponse<int>> RemoveRoleAsync(int userId, int roleId);
        Task<ApiResponse<object>> GetUserRolesAsync(int userId);
        Task<ApiResponse<UserRoleDto>> GetAllUserRolesAsync();
    }
    public class UserRoleService : IUserRoleService
    {
        private readonly IUserRoleRepository _userRoleRepository;

        public UserRoleService(IUserRoleRepository userRoleRepository)
        => _userRoleRepository = userRoleRepository;


        public async Task<ApiResponse<int>> AssignRoleAsync(int userId, int roleId)
        {
            if (!await _userRoleRepository.UserExistsAsync(userId))
                return ApiResponse<int>.Fail("User not found", StatusCodes.NotFound);

            if (!await _userRoleRepository.RoleExistsAsync(roleId))
                return ApiResponse<int>.Fail("Role not found", StatusCodes.NotFound);

            if (await _userRoleRepository.IsRoleAssignedAsync(userId, roleId))
                return ApiResponse<int>.Fail(Messages.AlreadyExists, StatusCodes.BadRequest);

            await _userRoleRepository.AssignRoleAsync(userId, roleId);

            return ApiResponse<int>.Success(
                roleId,
                "UserRole assigned successfully"
            );
        }

        public async Task<ApiResponse<int>> RemoveRoleAsync(int userId, int roleId)
        {
            if (!await _userRoleRepository.UserExistsAsync(userId))
                return ApiResponse<int>.Fail("User not found", StatusCodes.NotFound);

            if (!await _userRoleRepository.RoleExistsAsync(roleId))
                return ApiResponse<int>.Fail("Role not found", StatusCodes.NotFound);

            if (!await _userRoleRepository.IsRoleAssignedAsync(userId, roleId))
                return ApiResponse<int>.Fail("Role is not assigned to the user", StatusCodes.BadRequest);

            await _userRoleRepository.RemoveRoleAsync(userId, roleId);

            return ApiResponse<int>.Success(
                roleId,
                "UserRole removed successfully"
            );
        }


        public async Task<ApiResponse<object>> GetUserRolesAsync(int userId)
        {
            var roles = await _userRoleRepository.GetUserRolesAsync(userId);
            if (roles==null)
                return ApiResponse<object>.Fail("Role not found", StatusCodes.NotFound);
            return ApiResponse<object>.Success(
                roles,
                Messages.Success
            );
        }

        public async Task<ApiResponse<UserRoleDto>> GetAllUserRolesAsync()
        {
            var userroles = await _userRoleRepository.GetAllUserRolesAsync();
            if (userroles == null)
                return ApiResponse<UserRoleDto>.Fail("Role not found", StatusCodes.NotFound);
            return ApiResponse<UserRoleDto>.Success(
                userroles,
                Messages.Success
            );
        }
    }
}
