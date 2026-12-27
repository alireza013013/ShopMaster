using System;
using System.ComponentModel.DataAnnotations;
using ShopMaster.Domain.Base;

namespace ShopMaster.Domain.Entities;

public class User : BaseEntity
{
    [MaxLength(100)]
    public string FullName { get; set;} = string.Empty;

    [MaxLength(200)]
    public required string Email { get; set;}

    public required string PasswordHash { get; set;}

    [MaxLength(20)]
    public string? PhoneNumber { get; set;}

    public List<UserRole> UserRoles { get; set;} = new();

    public List<RefreshToken> RefreshTokens { get; set; } = new();

}
