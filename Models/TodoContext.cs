
using Microsoft.EntityFrameworkCore;

namespace Etsasy.Models;

public class TodoContext : DbContext
{
    public TodoContext(DbContextOptions<TodoContext> options)
        : base(options)
    {
    }

    public DbSet<Produits> Produits { get; set; } = null!;
    public DbSet<Utilisateurs> Utilisateurs { get; set; } = null!;
}