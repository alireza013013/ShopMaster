using System;

namespace ShopMaster.Application.Common.Exceptions;

public class BadRequestException : AppException
{
    public override string Code => "BadRequest";

    public BadRequestException(string message) : base(message)
    {
    }

    public BadRequestException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
