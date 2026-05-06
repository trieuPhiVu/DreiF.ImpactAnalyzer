using DreiF.ImpactAnalyzer.Api.Domain.Common.Errors;

namespace DreiF.ImpactAnalyzer.Api.Domain.Common.Results;

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public string Message { get; }
    public Error ErrorInfo { get; }

    protected Result(bool isSuccess, string message, Error error)
    {
        // Chặn trường hợp logic mâu thuẫn
        if (isSuccess && error != Error.None)
            throw new InvalidOperationException("Thành công không thể đi kèm lỗi.");
        if (!isSuccess && error == Error.None)
            throw new InvalidOperationException("Thất bại thì phải có lỗi cụ thể.");
        IsSuccess = isSuccess;
        Message = message;
        ErrorInfo = error;
    }
    public static Result Success(string message)
    {
        return new Result(true, message, Errors.Error.None);
    }

    public static Result Failure(string message, Error error)
    {
        return new Result(false, string.Empty, error);
    }
}

public class Result<T> : Result
{
    private readonly T? _value;

    protected Result(T? value, bool isSuccess, string message, Error error) : base(isSuccess, message, error)
    {
        _value = value;
    }
    public T Value => IsSuccess ? _value! : throw new InvalidOperationException("Không thể truy cập Value của một Result thất bại.");
    public static Result<T> Success(T value, string message)
    {
        return new Result<T>(value, true, message, Errors.Error.None);
    }

    public new static Result<T> Failure(string message, Error error)
    {
        return new Result<T>(default, false, message, error);
    }
}