using Microsoft.EntityFrameworkCore;

namespace WebApiP43X.Models;

public class ApiDbContext: DbContext
{

    public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options)
    {
    }

    public virtual DbSet<Client> Clients { get; set; }
    public virtual DbSet<Message> Messages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);


        modelBuilder.Entity<Message>()
            .HasOne(m => m.From)
            .WithMany(c => c.MessagesFrom)
            .HasForeignKey(m => m.FromId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Message>()
            .HasOne(m => m.To)
            .WithMany(c => c.MessagesTo)
            .HasForeignKey(m => m.ToId)
            .OnDelete(DeleteBehavior.Restrict);

    }

}
