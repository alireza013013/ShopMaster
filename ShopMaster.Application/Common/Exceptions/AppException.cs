using System;

namespace ShopMaster.Application.Common.Exceptions;

public abstract class AppException : Exception
{
    public abstract string Code { get; }

    protected AppException(string message) : base(message)
    {
    }

    protected AppException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
