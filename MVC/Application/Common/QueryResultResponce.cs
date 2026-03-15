namespace EmployeeManagement.Application.Common;

/// <summary>
/// Response wrapper for Query operations (GetById, GetAll with filters)
/// Contains data of type T and error information
/// </summary>
public class QueryResultResponce<T>
{
    public bool IsSuccess { get; set; }
    public T? Data { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;

    /// <summary>
    /// Create a successful result with data
    /// </summary>
    public static QueryResultResponce<T> Success(T data)
    {
        return new QueryResultResponce<T>
        {
            IsSuccess = true,
            Data = data,
            ErrorMessage = string.Empty
        };
    }

    /// <summary>
    /// Create a failure result with error message
    /// </summary>
    public static QueryResultResponce<T> Failure(string errorMessage)
    {
        return new QueryResultResponce<T>
        {
            IsSuccess = false,
            Data = default,
            ErrorMessage = errorMessage
        };
    }

    /// <summary>
    /// Create a not found result with error message
    /// </summary>
    public static QueryResultResponce<T> NotFound(string errorMessage)
    {
        return new QueryResultResponce<T>
        {
            IsSuccess = false,
            Data = default,
            ErrorMessage = errorMessage
        };
    }
}
