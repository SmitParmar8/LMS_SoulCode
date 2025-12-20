using LMS_SoulCode.Features.UserPermissions.DTOs;
using CreatePermissionRequest = LMS_SoulCode.Features.UserPermissions.DTOs.CreatePermissionRequest;
using LMS_SoulCode.Features.UserPermissions.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security;
using Microsoft.AspNetCore.Authorization;
using LMS_SoulCode.Features.UserPermissions.Models;

namespace LMS_SoulCode.Features.UserPermissions.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PermissionController : ControllerBase
    {
        private readonly IPermissionService _permissionService;

        public PermissionController(IPermissionService permissionService) 
            => _permissionService = permissionService;
        
        [HttpGet("list")]
        public async Task<IActionResult> GetAll()
        {
            var permissions = await _permissionService.GetAllAsync();
            return StatusCode(permissions.Code, permissions);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var permission = await _permissionService.GetByIdAsync(id);

            return StatusCode(permission.Code, permission);

        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreatePermissionRequest request)
        {
            var response = await _permissionService.CreateAsync(request.PermissionName);

            return StatusCode(response.Code, response);
        }


        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id,[FromBody] CreatePermissionRequest request)
        {
            var result = await _permissionService.UpdateAsync(id, request.PermissionName);

            return StatusCode(result.Code, result);
        }


        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _permissionService.DeleteAsync(id);

            return StatusCode(result.Code, result);
        }

    }
}
