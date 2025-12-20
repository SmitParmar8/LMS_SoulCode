using LMS_SoulCode.Features.Common;
using LMS_SoulCode.Features.CourseVideos.Models;
using LMS_SoulCode.Features.UserPermissions.Models;
using LMS_SoulCode.Features.UserPermissions.Repositories;
using System.Security;
using StatusCodes =  LMS_SoulCode.Features.Common.StatusCodes;


namespace LMS_SoulCode.Features.UserPermissions.Services
{
    public interface IPermissionService
    {
        Task<ApiResponse<object>> GetAllAsync();
        Task<ApiResponse<Permission?>> GetByIdAsync(int id);
        Task<ApiResponse<Permission>> CreateAsync(string name);
        Task<ApiResponse<object>> UpdateAsync(int id, string newName);
        Task<ApiResponse<object>> DeleteAsync(int id);
    }
    public class PermissionService : IPermissionService
    {
        private readonly IPermissionRepository _permission;

        public PermissionService(IPermissionRepository permissionRepo)
            =>_permission = permissionRepo;
        

        public async Task<ApiResponse<object>> GetAllAsync()
        {
            var permission = await _permission.GetAllAsync();

            if (permission == null || !permission.Any())
                return ApiResponse<object>.Fail(
                    "No permission found",
                StatusCodes.NotFound
                ); 

            return ApiResponse<object>.Success(permission, Messages.Success);
        }

        public async Task<ApiResponse<Permission>> GetByIdAsync(int id)
        {
            var permissionIds = await _permission.GetByIdAsync(id);
            if (permissionIds == null)
                return ApiResponse<Permission>.Fail(
                    "No permissio id found",
                StatusCodes.NotFound
                );
            return ApiResponse<Permission>.Success(permissionIds, Messages.Success);
        }



        //public async Task<Permission> CreateAsync(string name)
        //{
        //    var permission = new Permission { Name = name };
        //     await _permission.AddAsync(permission);
        //    return permission;
        //}
        public async Task<ApiResponse<Permission>> CreateAsync(string name)
        {
            var permission = new Permission
            {
                Name = name
            };

            await _permission.AddAsync(permission);

            return ApiResponse<Permission>.Success(
                permission,
                "Permission created successfully!"
            );
        }

        public async Task<ApiResponse<object>> UpdateAsync(int id, string newName)
        {
            var permission = await _permission.GetByIdAsync(id);

            if (permission == null)
                return ApiResponse<object>.Fail(
                    "Permission not found",
                    StatusCodes.NotFound
                );

            permission.Name = newName;
            await _permission.UpdateAsync(permission);

            return ApiResponse<object>.Success(
                null,
                "Permission updated successfully!"
            );
        }


        public async Task<ApiResponse<object>> DeleteAsync(int id)
        {
            var permission = await _permission.GetByIdAsync(id);

            if (permission == null)
                return ApiResponse<object>.Fail(
                    "Permission not found",
                    StatusCodes.NotFound
                );

            await _permission.DeleteAsync(permission);

            return ApiResponse<object>.Success(
                null,
                "Permission deleted successfully!"
            );
        }

    }
}
