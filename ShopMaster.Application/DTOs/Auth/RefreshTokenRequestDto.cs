using System;
using System.ComponentModel.DataAnnotations;

namespace ShopMaster.Application.DTOs.Auth;

public class RefreshTokenRequestDto
{
    [Required]
    public required string RefreshToken { get; set;}
}
