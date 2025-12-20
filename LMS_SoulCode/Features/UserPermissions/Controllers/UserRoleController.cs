using LMS_SoulCode.Features.UserPermissions.Models;
using LMS_SoulCode.Features.UserPermissions.DTOs;
using LMS_SoulCode.Features.UserPermissions.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Azure;

namespace LMS_SoulCode.Features.UserPermissions.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UserRoleController : ControllerBase
    {
        private readonly IUserRoleService _userRoleService;

        public UserRoleController(IUserRoleService userRoleService)
            => _userRoleService = userRoleService;

        [HttpGet("userrolelist")]
        public async Task<IActionResult> GetAllUserRoles()
        {
            var response = await _userRoleService.GetAllUserRolesAsync();
            return StatusCode(response.Code, response);
        }
        [HttpPost("assign")]
        public async Task<IActionResult> AssignRole([FromQuery] int userId, [FromQuery] int roleId)
        {
           var response= await _userRoleService.AssignRoleAsync(userId, roleId);
            //var response = new RoleResponse(roleId, "UserRole assigned successfully!");

            return StatusCode(response.Code, response);
        }

        [HttpDelete("remove")]
        public async Task<IActionResult> RemoveRole([FromQuery] int userId, [FromQuery] int roleId)
        {
            var result = await _userRoleService.RemoveRoleAsync(userId, roleId);
            return StatusCode(result.Code, result);
        }



        [HttpGet("{userId}")]
        public async Task<IActionResult> GetRoles(int userId)
        {
            var response = await _userRoleService.GetUserRolesAsync(userId);
            return StatusCode(response.Code, response);
        }
    }
}
