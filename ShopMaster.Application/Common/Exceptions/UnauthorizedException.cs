using System;

namespace ShopMaster.Application.Common.Exceptions;

public class UnauthorizedException : AppException
{
    public override string Code => "Unauthorized";

    public UnauthorizedException(string message) : base(message)
    {
    }

    public UnauthorizedException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
