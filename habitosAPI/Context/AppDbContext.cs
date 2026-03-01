using habitosAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace habitosAPI.Context;

public class AppDbContext : DbContext
{

    public AppDbContext (DbContextOptions<AppDbContext> options) : base(options)
    {

    }
    public DbSet<HabitosModel> Habitos { get; set; } 
}
