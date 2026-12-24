using System;
using ShopMaster.Domain.Base;

namespace ShopMaster.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set;} = string.Empty;

    public decimal Price { get; set; }
    public int Stock { get; set; }
}
