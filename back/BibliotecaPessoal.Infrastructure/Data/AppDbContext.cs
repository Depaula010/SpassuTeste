using BibliotecaPessoal.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaPessoal.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Registra o filtro global de soft delete — nenhuma query retornará registros deletados
        modelBuilder.Entity<Book>().HasQueryFilter(b => !b.IsDeleted);

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Author).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Genre).IsRequired().HasMaxLength(100);
            // Armazena o enum como string para legibilidade no arquivo .db
            entity.Property(e => e.ReadingStatus).HasConversion<string>().IsRequired();
        });
    }
}
