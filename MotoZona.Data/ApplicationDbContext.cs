using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MotoZona.Data.Entities;

namespace MotoZona.Data
{
    // Контекст на базата данни - пази всички таблици
    // Наследява IdentityDbContext, за да имаме потребители и роли
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Motorcycle> Motorcycles { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<PageContent> PageContents { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Не позволяваме да се изтрие категория или марка, ако има мотори в нея
            builder.Entity<Motorcycle>()
                .HasOne(m => m.Category)
                .WithMany(c => c.Motorcycles)
                .HasForeignKey(m => m.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Motorcycle>()
                .HasOne(m => m.Brand)
                .WithMany(b => b.Motorcycles)
                .HasForeignKey(m => m.BrandId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ако се изтрие мотор, не трябва да се трият старите поръчки
            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Motorcycle)
                .WithMany()
                .HasForeignKey(oi => oi.MotorcycleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PageContent>()
                .HasIndex(p => p.Key)
                .IsUnique();
        }
    }
}
