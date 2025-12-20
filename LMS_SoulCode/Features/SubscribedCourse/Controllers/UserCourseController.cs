using Azure;
using LMS_SoulCode.Features.Auth.Models;
using LMS_SoulCode.Features.SubscribedCourse.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LMS_SoulCode.Features.SubscribedCourse.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // must be authenticated
    public class UserCourseController : ControllerBase
    {
        private readonly IUserCourseService _service;
        public UserCourseController(IUserCourseService service) => _service = service;

        private int GetUserIdFromClaims()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new Exception("UserId claim missing");
            return int.Parse(userIdClaim);
        }

        [HttpPost("subscribe")]
        public async Task<IActionResult> Subscribe([FromBody] SubscribeRequest req)
        {
            var userId = GetUserIdFromClaims();
            var response = await _service.SubscribeAsync(userId, req.CourseId);
            return StatusCode(response.Code, response);
        }

        [HttpPost("unsubscribe")]
        public async Task<IActionResult> Unsubscribe([FromBody] SubscribeRequest req)
        {
            var userId = GetUserIdFromClaims();
            var response = await _service.UnsubscribeAsync(userId, req.CourseId);
            return StatusCode(response.Code, response);
        }

        [HttpGet("my-courses")]
        public async Task<IActionResult> MyCourses()
        {
            var userId = GetUserIdFromClaims();
            var response = await _service.GetUserCoursesAsync(userId);
            //var result = courses.Select(c => new
            //{
            //    c.CourseId,
            //    c.Course.Title,
            //    c.SubscribedAt,
            //    c.IsActive
            //});
            //return Ok(courses);
            return StatusCode(response.Code, response);

        }

        [HttpGet("Subscribed-List")]
        public async Task<IActionResult> GetAllSubscribed()
        {
            var permissions = await _service.GetAllSubscribedAsync();
            return Ok(permissions);
        }

        [HttpGet("check/{courseId}")]
        public async Task<IActionResult> Check(int courseId)
        {
            var userId = GetUserIdFromClaims();
            var isSubscribed = await _service.IsSubscribedAsync(userId, courseId);
            //return Ok(new { courseId, isSubscribed });
            return StatusCode(isSubscribed.Code, isSubscribed);

        }
    }

    public record SubscribeRequest(int CourseId);
}
