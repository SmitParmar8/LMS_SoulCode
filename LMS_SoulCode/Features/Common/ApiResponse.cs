namespace LMS_SoulCode.Features.Common
{

    public class ApiResponse<T>
    {
        public int Code { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<T?> Data { get; set; } = new();

        public static ApiResponse<T> Success(IEnumerable<T> data, string message = "Success")
        {
            return new ApiResponse<T>
            {
                Code = StatusCodes.Success,
                Message = message,
                Data = data?.ToList()?? new List<T>()
            };
        }
        // ✅ For SINGLE object
        public static ApiResponse<T> Success(T data, string message = "Success")
        {
            return new ApiResponse<T>
            {
                Code = StatusCodes.Success,
                Message = message,
                Data = data == null ? new List<T>() : new List<T> { data }
            };
        }
        public static ApiResponse<T> Fail(string message, int code)
        {
            return new ApiResponse<T>
            {
                Code = code,
                Message = message,
                Data = new List<T>()
            };
        }
    }
}
