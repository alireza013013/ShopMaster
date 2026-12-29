using System;
using ShopMaster.Domain.Base;

namespace ShopMaster.Domain.Entities;

public class Cart : BaseEntity
{
    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

    public List<CartItem> Items { get; set; } = new();
}
