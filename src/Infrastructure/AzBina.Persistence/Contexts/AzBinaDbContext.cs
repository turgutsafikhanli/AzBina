using Microsoft.EntityFrameworkCore;

namespace AzBina.Persistence.Contexts;

public class AzBinaDbContext:DbContext
{
    public AzBinaDbContext(DbContextOptions<AzBinaDbContext> options) : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
