using System;

namespace ShopMaster.Application.Common.Exceptions;

public class NotFoundException : AppException
{
    public override string Code => "NotFound";
    public NotFoundException(string message) : base(message)
    {
    }

    public NotFoundException(string message, Exception innerException) : base(message, innerException)
    {
    }

}
