using Microsoft.EntityFrameworkCore;
using EasyOrderBackend.Models;

namespace EasyOrderBackend.Data
{
    public class EasyOrderDbContext(DbContextOptions<EasyOrderDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<MenuItem> MenuItems { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderItem> OrderItems { get; set; } = null!;
        public DbSet<OrderRequest> OrderRequests { get; set; } = null!;
        public DbSet<Address> Addresses { get; set; } = null!;
        public DbSet<InvoiceProfile> InvoiceProfiles { get; set; } = null!;
        public DbSet<Message> Messages { get; set; } = null!;
        public DbSet<ChatMessage> ChatMessages { get; set; } = null!;
        public DbSet<Coupon> Coupons { get; set; } = null!;
        public DbSet<UserCoupon> UserCoupons { get; set; } = null!;
        public DbSet<Review> Reviews { get; set; } = null!;
        public DbSet<TableQrCode> TableQrCodes { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.MenuItem)
                .WithMany(mi => mi.OrderItems)
                .HasForeignKey(oi => oi.MenuItemId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderRequest>()
                .HasOne(r => r.Order)
                .WithMany(o => o.OrderRequests)
                .HasForeignKey(r => r.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MenuItem>()
                .HasOne(mi => mi.Category)
                .WithMany(c => c.MenuItems)
                .HasForeignKey(mi => mi.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Address>()
                .HasOne(a => a.User)
                .WithMany(u => u.Addresses)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<InvoiceProfile>()
                .HasOne(i => i.User)
                .WithOne(u => u.InvoiceProfile)
                .HasForeignKey<InvoiceProfile>(i => i.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.User)
                .WithMany(u => u.Messages)
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChatMessage>()
                .HasOne(m => m.User)
                .WithMany(u => u.ChatMessages)
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserCoupon>()
                .HasOne(uc => uc.User)
                .WithMany(u => u.UserCoupons)
                .HasForeignKey(uc => uc.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserCoupon>()
                .HasOne(uc => uc.Coupon)
                .WithMany(c => c.UserCoupons)
                .HasForeignKey(uc => uc.CouponId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Category>()
                .HasIndex(c => c.Name)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.OpenId)
                .IsUnique();

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.OrderNumber)
                .IsUnique();

            modelBuilder.Entity<OrderRequest>()
                .HasIndex(r => new { r.UserId, r.ClientRequestId })
                .IsUnique();

            modelBuilder.Entity<Order>()
                .HasIndex(o => new { o.TableNumber, o.Status });

            modelBuilder.Entity<Order>()
                .Property(o => o.UpdatedAt)
                .IsConcurrencyToken();

            modelBuilder.Entity<MenuItem>()
                .HasIndex(mi => new { mi.CategoryId, mi.SortOrder });

            modelBuilder.Entity<Address>()
                .HasIndex(a => a.UserId);

            modelBuilder.Entity<InvoiceProfile>()
                .HasIndex(i => i.UserId)
                .IsUnique();

            modelBuilder.Entity<Message>()
                .HasIndex(m => new { m.UserId, m.IsRead, m.CreatedAt });

            modelBuilder.Entity<ChatMessage>()
                .HasIndex(m => new { m.UserId, m.CreatedAt });

            modelBuilder.Entity<ChatMessage>()
                .HasIndex(m => new { m.UserId, m.IsReadByAdmin, m.CreatedAt });

            modelBuilder.Entity<ChatMessage>()
                .HasIndex(m => new { m.UserId, m.IsReadByUser, m.CreatedAt });

            modelBuilder.Entity<UserCoupon>()
                .HasIndex(uc => new { uc.UserId, uc.CouponId })
                .IsUnique();

            modelBuilder.Entity<TableQrCode>()
                .HasIndex(t => t.TableNumber)
                .IsUnique();

            modelBuilder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.MenuItem)
                .WithMany()
                .HasForeignKey(r => r.MenuItemId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Order)
                .WithMany()
                .HasForeignKey(r => r.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Review>()
                .HasIndex(r => r.MenuItemId);
            
            modelBuilder.Entity<Review>()
                .HasIndex(r => r.UserId);
        }
    }
}
