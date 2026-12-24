using System;
using Microsoft.EntityFrameworkCore;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products { get; set;}
}
