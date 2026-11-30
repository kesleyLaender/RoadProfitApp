using System.Diagnostics.CodeAnalysis;

namespace RoadProfitApp.CLI.Common;

public readonly record struct Success;

// ErrorOr
public sealed record ErrorOr<TValue>
{
    private readonly TValue? _value;
    private readonly Error? _error;

    public bool IsSuccess => _error is null;
    public bool IsFailure => !IsSuccess;
    public string? Warning { get; init; }
    public string? Details { get; init; }
    public bool HasWarning => !string.IsNullOrWhiteSpace(Warning);

    public ErrorOr(TValue value, string? warning = null, string? details = null)
    {
        _value = value;
        _error = null;
        Warning = warning;
        Details = details;
    }

    public ErrorOr(Error error)
    {
        _value = default;
        _error = error;
        Warning = null;
        Details = null;
    }

    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException(
            "Não é possível acessar Value de um ErrorOr com falha.");

    public Error Error => IsFailure
        ? _error!
        : throw new InvalidOperationException(
            "Não é possivel acessar Error de um ErrorOr com Sucesso.");

    public static implicit operator ErrorOr<TValue>(TValue value) => new (value);
    public static implicit operator ErrorOr<TValue>(Error error) => new(error);

    public static ErrorOr<TValue> Ok(TValue value) => new (value);
    public static ErrorOr<TValue> Fail(Error error) => new (error);

    public void Switch(Action<TValue> onSuccess, Action<Error> onError)
    {
        if(IsFailure)
        {
            onError(_error!);
            return;
        }

        onSuccess(_value!);
    }

    public TResult Match<TResult>(Func<TValue, TResult> onSuccess, Func<Error, TResult> onError)
        => IsSuccess ? onSuccess(_value!) : onError(_error!);

    public bool IsFail(
         [MaybeNullWhen(true] out TValue value,
         [NotNullWhen(true)] out Error? error)
    {
       if(IsFailure)
       {
           value = default!;
           error = _error!;
           return true;
       }
       
       value = _value!;
       error = null;
       return false;
    }

    public bool IsFail([NotNullWhen(true)] out Error? error)
    {
        if(IsFailure)
        {
            error = _error!;
            return true;
        }

        error = null;
        return false;
    }
}


// Error
public sealed record Error(
    ErrorType Type,
    string Message)
{
    public static Error Confirmation(string message)
        => new (ErrorType.Confirmation, message);

    public static Error Validation(string message)
        => new (ErrorType.Validation, message);

    public static Error NotFound(string message)
        => new (ErrorType.NotFound, message);

    public static Error Operational(string message)
        => new (ErrorType.Operational, message); 

    public static Error Critical(string message)
        => new (ErrorType.Critical, message);

    public static Error Conflict(string message)
        => new (ErrorType.Conflict, message);       

    
}

public enum ErrorType
{
    Operational,
    Critical,
    Validation,
    NotFound,
    Confirmation,
    Conflict
}

public static class Result
{
    public static Success Success => new();
}

public static class ErrorOrExtensions
{
    public static ErrorOr<TValue> WithWarning<TValue>(
        this TValue value,
        string warning,
        string? details = null)
        => new ErrorOr<TValue>(value, warning, details);
}