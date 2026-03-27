namespace LatihanDotnet.DTOs;

public interface IApiResponse
{
    int StatusCode { get; set; }
    string Message { get; set; }
}

public interface IApiResponse<T> : IApiResponse
{
    T? Data { get; set; }
}

public class ApiResponse : IApiResponse
{
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;

    public static ApiResponse Success(string message = "Success")
        => new() { StatusCode = 200, Message = message };

    public static ApiResponse BadRequest(string message)
        => new() { StatusCode = 400, Message = message };

    public static ApiResponse NotFound(string message = "Not Found")
        => new() { StatusCode = 404, Message = message };

    public static ApiResponse InternalError(string message = "Internal Server Error")
        => new() { StatusCode = 500, Message = message };
}

public class ApiResponse<T> : IApiResponse<T>
{
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }

    public static ApiResponse<T> Success(T data, string message = "Success")
        => new() { StatusCode = 200, Message = message, Data = data };

    public static ApiResponse<T> BadRequest(string message)
        => new() { StatusCode = 400, Message = message };

    public static ApiResponse<T> InternalError(string message = "Internal Server Error")
        => new() { StatusCode = 500, Message = message };
}
