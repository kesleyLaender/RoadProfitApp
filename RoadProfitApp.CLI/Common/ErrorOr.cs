using System.Diagnostics.CodeAnalysis;

namespace RoadProfitApp.CLI.Common;

public readonly record struct Success;

// ErrorOr
public sealed record ErrorOr<TValue>
{
    private readonly TValue? _value;
    private readonly List<Error> _errors;

    public bool IsFailure => _errors.Count > 0;
    public bool IsSuccess => !IsFailure;

    private ErrorOr(TValue value)
    {
        _value = value;
        _errors = [];
    }

    private ErrorOr(List<Error> errors)
    {
        _value = default;
        _errors = errors;
    }

    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException(
            "Não é possível acessar Value de um resultado com falha.");

    public IReadOnlyList<Error> Errors => IsFailure
        ? _errors
        : throw new InvalidOperationException(
            "Não é possivel acessar Error de um resultado com Sucesso.");

    public Error FirstError => Errors[0];

    public static implicit operator ErrorOr<TValue>(TValue value) => new (value);
    public static implicit operator ErrorOr<TValue>(Error error) => new ([error]);
    public static implicit operator ErrorOr<TValue>(List<Error> errors) => new (errors);

    public static ErrorOr<TValue> Ok(TValue value) => new (value);
    public static ErrorOr<TValue> Fail(Error error) => new([error]);
    public static ErrorOr<TValue> Fail(List<Error> errors) => new (errors);

    public bool IsFail(
         [NotNullWhen(true)] out List<Error> errors,
         [MaybeNullWhen(true)] out TValue value)
    {
       if(IsFailure)
       {
           value = default!;
           errors = _errors;
           return true;
       }
       
       value = _value!;
       errors = [];
       return false;
    }

    public bool IsFail([NotNullWhen(true)] out List<Error> errors)
    {
        if(IsFailure)
        {
            errors = _errors;
            return true;
        }

        errors = [];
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

public static class ErrorListExtensions
{
    extension(IReadOnlyList<Error> errors)
    {
        public Error FirstError => errors[0];
        public string FirstMessage => errors[0].Message;
    }
}