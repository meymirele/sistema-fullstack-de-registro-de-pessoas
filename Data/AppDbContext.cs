using Microsoft.EntityFrameworkCore;
using CadastroPessoas.Models;

namespace CadastroPessoas.Data;

public class AppDbContext : DbContext {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    // Aqui dizemos que queremos uma tabela de Pessoas baseada no nosso Model
    public DbSet<Pessoa> Pessoas => Set<Pessoa>();
}
