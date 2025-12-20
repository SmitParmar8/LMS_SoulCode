using LMS_SoulCode.Features.Common;
using LMS_SoulCode.Features.Course.Models;
using LMS_SoulCode.Features.CourseVideos.Models;
using LMS_SoulCode.Features.CourseVideos.Repositories;
using StatusCodes = LMS_SoulCode.Features.Common.StatusCodes;

namespace LMS_SoulCode.Features.CourseVideos.Services
{
    public class CourseVideoService
    {
        private readonly ICourseVideoRepository _videoRepo;
        private readonly IWebHostEnvironment _env;

        public CourseVideoService(ICourseVideoRepository repository, IWebHostEnvironment env)
        {
            _videoRepo = repository;
            _env = env;
        }

        public async Task<ApiResponse<CourseVideo>> GetByCourseAsync(int courseId)
        {
            var courseVideos = await _videoRepo.GetByCourseIdAsync(courseId);

            if (courseVideos == null)
                return ApiResponse<CourseVideo>.Fail(
                    "No videos found for this courseId",
                    StatusCodes.NotFound
                );

            return ApiResponse<CourseVideo>.Success(courseVideos, Messages.Success);
        }

        public async Task <ApiResponse<CourseVideo>> GetAllCourseVideoAsync()
        {
            var courseVideos = await _videoRepo.GetAllCourseVideoAsync();
            if (courseVideos == null || !courseVideos.Any())
                return ApiResponse<CourseVideo>.Fail(
                    "No videos found for any course",
                    StatusCodes.NotFound
                );
            return ApiResponse<CourseVideo>.Success(courseVideos, Messages.Success);

        }


    }
}
