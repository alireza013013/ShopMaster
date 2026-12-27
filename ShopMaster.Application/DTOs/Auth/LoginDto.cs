using System;
using System.ComponentModel.DataAnnotations;

namespace ShopMaster.Application.DTOs.Auth;

public class LoginDto
{
    [Required]
    [EmailAddress]
    public required string Email { get; set;}

    [Required]
    [MinLength(12)]
    [MaxLength(72)]
    public required string Password { get; set;}
}
