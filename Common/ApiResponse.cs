using Newtonsoft.Json;

namespace Server.Common
{
    public class ApiResponse<T>
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }

        public ApiResponse(int code, string message, T data)
        {
            Code = code;
            Message = message;
            Data = data;
        }

        public static ApiResponse<T> Success(T data, string message = "success")
        {
            return new ApiResponse<T>(0, message, data);
        }

        public static ApiResponse<T> Fail(string message, int code = -1)
        {
            return new ApiResponse<T>(code, message, default(T));
        }

        public override string ToString()
        {
            return JsonConvert.SerializeObject(this);
        }
    }
}
