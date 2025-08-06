using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ChainStoreSalesManagement.Models;

namespace ChainStoreSalesManagement.Data
{
    /// <summary>
    /// DbContext chính cho hệ thống quản lý chuỗi cửa hàng.
    /// </summary>
public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<ProductCategory> ProductCategories { get; set; }
    public DbSet<ProductImage> ProductImages { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Store - Owner (ShopOwner)
            builder.Entity<Store>()
                .HasOne(s => s.Owner)
                .WithMany()
                .HasForeignKey(s => s.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Store - Employees (ApplicationUser)
            builder.Entity<Store>()
                .HasMany(s => s.Employees)
                .WithOne()
                .HasForeignKey(u => u.StoreId)
                .OnDelete(DeleteBehavior.SetNull);

            // Product - Store
            builder.Entity<Product>()
                .HasOne<Store>(p => p.Store)
                .WithMany()
                .HasForeignKey(p => p.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            // Product - ProductCategory
            builder.Entity<Product>()
                .HasOne<ProductCategory>(p => p.ProductCategory)
                .WithMany(pc => pc.Products)
                .HasForeignKey(p => p.ProductCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Order - Store
            builder.Entity<Order>()
                .HasOne<Store>(o => o.Store)
                .WithMany()
                .HasForeignKey(o => o.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            // OrderDetail - Order
            builder.Entity<OrderDetail>()
                .HasOne(od => od.Order)
                .WithMany(o => o.OrderDetails)
                .HasForeignKey(od => od.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            // OrderDetail - Product
            builder.Entity<OrderDetail>()
                .HasOne(od => od.Product)
                .WithMany()
                .HasForeignKey(od => od.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // RestockRequest - Product
            builder.Entity<RestockRequest>()
                .HasOne(rr => rr.Product)
                .WithMany()
                .HasForeignKey(rr => rr.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // RestockRequest - Requester (ApplicationUser)
            builder.Entity<RestockRequest>()
                .HasOne(rr => rr.Requester)
                .WithMany()
                .HasForeignKey(rr => rr.RequesterId)
                .OnDelete(DeleteBehavior.SetNull);

            // SaleReport - Store
            builder.Entity<SaleReport>()
                .HasOne(sr => sr.Store)
                .WithMany()
                .HasForeignKey(sr => sr.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            // SaleReport - User
            builder.Entity<SaleReport>()
                .HasOne(sr => sr.User)
                .WithMany()
                .HasForeignKey(sr => sr.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // StoreSubscription - Store
            builder.Entity<StoreSubscription>()
                .HasOne(ss => ss.Store)
                .WithMany()
                .HasForeignKey(ss => ss.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            // StoreSubscription - SubscriptionPlan
            builder.Entity<StoreSubscription>()
                .HasOne(ss => ss.SubscriptionPlan)
                .WithMany()
                .HasForeignKey(ss => ss.SubscriptionPlanId)
                .OnDelete(DeleteBehavior.Restrict);

            // Coupon - Store
            builder.Entity<Coupon>()
                .HasOne(c => c.Store)
                .WithMany()
                .HasForeignKey(c => c.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            // Payment - Order
            builder.Entity<Payment>()
                .HasOne(p => p.Order)
                .WithMany()
                .HasForeignKey(p => p.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            // ErrorLog - User
            builder.Entity<ErrorLog>()
                .HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        }

        public DbSet<Store> Stores { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<RestockRequest> RestockRequests { get; set; }
        public DbSet<SaleReport> SaleReports { get; set; }
        public DbSet<UserActivityLog> UserActivityLogs { get; set; }
        public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
        public DbSet<StoreSubscription> StoreSubscriptions { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<ErrorLog> ErrorLogs { get; set; }
    }
}
