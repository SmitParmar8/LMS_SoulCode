using LMS_SoulCode.Features.Common;
using LMS_SoulCode.Features.SubscribedCourse.Models;
using LMS_SoulCode.Features.SubscribedCourse.Repositories;

namespace LMS_SoulCode.Features.SubscribedCourse.Services
{
    public interface IUserCourseService
    {
        Task<ApiResponse<object>> SubscribeAsync(int userId, int courseId);
        Task<ApiResponse<object>> UnsubscribeAsync(int userId, int courseId);
        Task<ApiResponse<bool>> IsSubscribedAsync(int userId, int courseId);
        Task<ApiResponse<UserCourse>> GetUserCoursesAsync(int userId);
        Task<ApiResponse<object>> GetAllSubscribedAsync();
        
    }

    public class UserCourseService : IUserCourseService
    {
        private readonly IUserCourseRepository _repo;
        public UserCourseService(IUserCourseRepository repo) => _repo = repo;

        public async Task<ApiResponse<object>> SubscribeAsync(int userId, int courseId)
        {
            var uc = new UserCourse
            {
                UserId = userId,
                CourseId = courseId,
                SubscribedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repo.SubscribeAsync(uc);
            await _repo.SaveChangesAsync();

            return ApiResponse<object>.Success(
                new { courseId },
                "Subscribed successfully"
            );
        }


        //public async Task UnsubscribeAsync(int userId, int courseId)
        //{
        //    var uc = new UserCourse { UserId = userId, CourseId = courseId };
        //    await _repo.UnsubscribeAsync(uc);
        //    await _repo.SaveChangesAsync();
        //}

        public async Task<ApiResponse<object>> UnsubscribeAsync(int userId, int courseId)
        {
            var uc = new UserCourse { UserId = userId, CourseId = courseId };

            await _repo.UnsubscribeAsync(uc);
            await _repo.SaveChangesAsync();

            return ApiResponse<object>.Success(
                new { courseId },
                "Unsubscribed successfully"
            );
        }

        public async Task<ApiResponse<bool>> IsSubscribedAsync(int userId, int courseId)
        {
            var result = await _repo.IsSubscribedAsync(userId, courseId);
            return ApiResponse<bool>.Success(result);
        }

        public async Task<ApiResponse<UserCourse>> GetUserCoursesAsync(int userId)
        {
            var courses = await _repo.GetByUserAsync(userId);
            return ApiResponse<UserCourse>.Success(courses);
        }

        public async Task<ApiResponse<object>> GetAllSubscribedAsync()
        {
            var data = await _repo.GetAllSubscribedAsync();
            return ApiResponse<object>.Success(data);
        }

    }
}
