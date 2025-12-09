using Microsoft.EntityFrameworkCore;
using ProjetoPersonagens.Models;

namespace ProjetoPersonagens.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options){}

        public DbSet<Personagem> Personagem {get; set;}
    }
}