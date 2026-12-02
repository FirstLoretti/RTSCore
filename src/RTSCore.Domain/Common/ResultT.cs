using System.Diagnostics.CodeAnalysis;

using RTSCore.Domain.Errors;

namespace RTSCore.Domain.Common;

public readonly struct Result<T>
{
    [MemberNotNullWhen(false, nameof(Error))]
    public bool IsSuccess { get; }

    [MemberNotNullWhen(true, nameof(Error))]
    public bool IsFailure => !IsSuccess;
    public Error? Error { get; }

    [AllowNull]
    public T Value => IsSuccess
        ? field!
        : throw new InvalidOperationException("Cannot access Value on a failed result");

    private Result(bool isSuccess, T? result, Error? error)
    {
        IsSuccess = isSuccess;
        Value = result;
        Error = error;
    }

    public static Result<T> Success(T value) => new(true, value, null);
    public static Result<T> Failure(Error error) => new(false, default, error);

    public static implicit operator Result<T>(T value) => Success(value);
    public static implicit operator Result<T>(Error error) => Failure(error);
}