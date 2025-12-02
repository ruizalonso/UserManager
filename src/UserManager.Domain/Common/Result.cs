using System;

namespace UserManager.Domain.Common;

/// <summary>
/// Representa el resultado de una operación.
/// </summary>
/// <typeparam name="T">Tipo del valor de retorno en caso de éxito.</typeparam>
public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? ErrorMessage { get; }

    private Result(bool isSuccess, T? value, string? errorMessage)
    {
        IsSuccess = isSuccess;
        Value = value;
        ErrorMessage = errorMessage;
    }

    /// <summary>
    /// Crea un resultado exitoso.
    /// </summary>
    /// <param name="value">Valor de retorno.</param>
    /// <returns>Resultado exitoso.</returns>
    public static Result<T> Success(T value) => new Result<T>(true, value, null);

    /// <summary>
    /// Crea un resultado fallido.
    /// </summary>
    /// <param name="errorMessage">Mensaje de error.</param>
    /// <returns>Resultado fallido.</returns>
    public static Result<T> Failure(string errorMessage) => new Result<T>(false, default, errorMessage);
}

/// <summary>
/// Representa el resultado de una operación sin valor de retorno.
/// </summary>
public class Result
{
    public bool IsSuccess { get; }
    public string? ErrorMessage { get; }

    private Result(bool isSuccess, string? errorMessage)
    {
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
    }

    /// <summary>
    /// Crea un resultado exitoso.
    /// </summary>
    /// <returns>Resultado exitoso.</returns>
    public static Result Success() => new Result(true, null);

    /// <summary>
    /// Crea un resultado fallido.
    /// </summary>
    /// <param name="errorMessage">Mensaje de error.</param>
    /// <returns>Resultado fallido.</returns>
    public static Result Failure(string errorMessage) => new Result(false, errorMessage);
}
