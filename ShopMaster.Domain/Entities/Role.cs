using System;
using System.ComponentModel.DataAnnotations;
using ShopMaster.Domain.Base;

namespace ShopMaster.Domain.Entities;

public class Role : BaseEntity
{
    [MaxLength(100)]
    public required string Name { get; set; }

    public List<UserRole> UserRoles { get; set; } = new();
}
