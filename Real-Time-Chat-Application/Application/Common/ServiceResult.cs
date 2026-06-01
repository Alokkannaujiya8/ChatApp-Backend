namespace Real_Time_Chat_Application.Application.Common;

public enum ServiceResultStatus
{
    Success,
    BadRequest,
    Unauthorized,
    Forbidden,
    NotFound,
    Conflict
}

public record ServiceResult<T>(ServiceResultStatus Status, T? Value = default, string? Error = null)
{
    public static ServiceResult<T> Success(T value) => new(ServiceResultStatus.Success, value);
    public static ServiceResult<T> BadRequest(string error) => new(ServiceResultStatus.BadRequest, default, error);
    public static ServiceResult<T> Unauthorized(string error) => new(ServiceResultStatus.Unauthorized, default, error);
    public static ServiceResult<T> Forbidden(string error = "Forbidden.") => new(ServiceResultStatus.Forbidden, default, error);
    public static ServiceResult<T> NotFound(string error) => new(ServiceResultStatus.NotFound, default, error);
    public static ServiceResult<T> Conflict(string error) => new(ServiceResultStatus.Conflict, default, error);
}

public record ServiceResult(ServiceResultStatus Status, string? Error = null)
{
    public static ServiceResult Success() => new(ServiceResultStatus.Success);
    public static ServiceResult Forbidden(string error = "Forbidden.") => new(ServiceResultStatus.Forbidden, error);
}
