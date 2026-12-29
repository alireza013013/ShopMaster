using System;

namespace ShopMaster.Application.Common.Exceptions;

public class ConflictException : AppException
{
    public override string Code => "Conflict";

    public ConflictException(string message) : base(message)
    {
    }

    public ConflictException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
