using System;

namespace ShopMaster.Api.Common;

public class ApiResponse<T>
{
    public bool Succeeded { get; set; } 
    public string? Message { get; set; }

    public T? Data { get; set;}

    public List<ApiError> Errors { get; set; } = new();

    public string? TraceId { get; set; }

    public static ApiResponse<T> Success(T data, string? message = null)
    {
        return new ApiResponse<T>
        {
            Data = data,
            Message = message,
            Succeeded = true,
        };
    }

    public static ApiResponse<T> Fail(string message, IEnumerable<ApiError> apiErrors)
    {
        return new ApiResponse<T>
        {
            Message = message,
            Succeeded = false,
            Errors = apiErrors.ToList()
        };
    }
}
