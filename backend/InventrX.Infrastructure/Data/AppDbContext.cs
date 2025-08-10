using InventrX.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace InventrX.Infrastructure.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opetions) : base(opetions) {}

        public DbSet<Users> Users { get; set; }
        public DbSet<Roles> Roles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Users>()
                .HasOne(u => u.Roles)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId);

            // JSONB column for extra metadata
            /*[Column(TypeName = "jsonb")]
            public JsonDocument Metadata { get; set; } */ // or Dictionary<string, object>
        }

    }
}
