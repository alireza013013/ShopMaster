using System;
using System.ComponentModel.DataAnnotations;
using ShopMaster.Domain.Base;

namespace ShopMaster.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public Guid UserId { get; set; }

    [MaxLength(200)]
    public string TokenHash {get; set;} = string.Empty;

    public DateTime ExpiresAt { get; set; }

    public DateTime? RevokedAt {get; set; }

    [MaxLength(200)]
    public string? ReplacedByTokenHash {get; set;}

    public User User { get; set; } = null!;

    public bool IsActive =>
        RevokedAt == null &&
        ExpiresAt > DateTime.UtcNow;

}
