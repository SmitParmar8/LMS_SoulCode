using LMS_SoulCode.Features.UserPermissions.Services;
using LMS_SoulCode.Features.UserPermissions.DTOs;
using LMS_SoulCode.Features.UserPermissions.Validators;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using RoleRequest= LMS_SoulCode.Features.UserPermissions.DTOs.RoleRequest;
using CreateRoleRequest = LMS_SoulCode.Features.UserPermissions.DTOs.CreateRoleRequest;
using Microsoft.AspNetCore.Authorization;

//using UpdateRoleRequest = LMS_SoulCode.Features.UserPermissions.Models.UpdateRoleRequest;
namespace LMS_SoulCode.Features.UserPermissions.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
            => _roleService = roleService;

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateRoleRequest request)
        {
            var validator = new RoleValidators.CreateRoleRequestValidator();
            var result = await validator.ValidateAsync(request);

            if (!result.IsValid)
                return BadRequest(result.Errors.Select(e => e.ErrorMessage));

            var response = await _roleService.CreateAsync(request);
            return StatusCode(response.Code, response);
        }


        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateRoleRequest request)
        {
            var validator = new RoleValidators.CreateRoleRequestValidator();
            var result = await validator.ValidateAsync(request);

            if (!result.IsValid)
                return BadRequest(result.Errors.Select(e => e.ErrorMessage));

            var response = await _roleService.UpdateAsync(id, request);
            return StatusCode(response.Code, response);
        }


        [HttpGet("list")]
        public async Task<IActionResult> GetAll()
        {
            var response = await _roleService.GetAllAsync();
            return StatusCode(response.Code, response);
        }

        [HttpGet("RolePermissionlist")]
        public async Task<IActionResult> GetAllRolePermissionAsync()
        {
            var response = await _roleService.GetAllRolePermissionAsync();
            return StatusCode(response.Code, response);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _roleService.GetByIdAsync(id);
            return StatusCode(response.Code, response);
        }


        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _roleService.DeleteAsync(id);
            return StatusCode(response.Code, response);
        }

    }


}
