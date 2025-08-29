using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OishiBite.Models;
using OishiBite.Models.Cart;
using OishiBite.Models.Menu;
using OishiBite.Models.MenuModels;
using OishiBite.Models.OrdersModels;
using OishiBite.Models.RecommendModels;
using System;

namespace OishiBite.Data
{
    public class ApplicationDbContext : IdentityDbContext<Users>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<MenuCategory> MenuCategories { get; set; }
        public DbSet<SpecialDeal> SpecialDeals { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Recommendation> Recommendations { get; set; }
        public DbSet<Trendings> Trendings {  get; set; }
        public DbSet<MenuReview> MenuReviews { get; set; }
        public DbSet<Review> Reviews { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Convert OrderStatus enum to string in the database
            modelBuilder.Entity<Order>()
                .Property(o => o.Status)
                .HasConversion<string>();

            // Configure primary keys
            modelBuilder.Entity<MenuItem>()
                .HasKey(m => m.M_Id);

            modelBuilder.Entity<MenuCategory>()
                .HasKey(c => c.Mc_Id);

            modelBuilder.Entity<Order>()
                .HasKey(o => o.OrderId);

            modelBuilder.Entity<OrderItem>()
                .HasKey(oi => oi.OrderItemId);

            modelBuilder.Entity<SpecialDeal>()
                .HasKey(sd => sd.Id);

            // Disable value generation for seeding
            modelBuilder.Entity<MenuCategory>()
                .Property(c => c.Mc_Id)
                .ValueGeneratedNever();

            modelBuilder.Entity<MenuItem>()
             .Property(m => m.M_Id)
             .ValueGeneratedOnAdd();
            // Configure Price precision
            modelBuilder.Entity<MenuItem>()
                .Property(m => m.Price)
                .HasPrecision(18, 2);

            // Configure CreatedAt to have SQL Server default GETDATE()
            modelBuilder.Entity<MenuItem>()
                .Property(m => m.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            // Configure relationships
            modelBuilder.Entity<MenuItem>()
                .HasOne(m => m.Category)
                .WithMany(c => c.MenuItems)
                .HasForeignKey(m => m.Mc_Id);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId);

            modelBuilder.Entity<CartItem>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.MenuItem)
                .WithMany(m => m.OrderItems)
                .HasForeignKey(oi => oi.M_Id);

            // Seed Menu Categories with fixed static data
            modelBuilder.Entity<MenuCategory>().HasData(
                new MenuCategory
                {
                    Mc_Id = 1,
                    Name = "Main Course",
                    Slug = "main-course",
                    ImagePath = "/images/categories/maincourse.jpg",
                    ItemCount = 3
                },
                new MenuCategory
                {
                    Mc_Id = 2,
                    Name = "Appetizer",
                    Slug = "appetizer",
                    ImagePath = "/images/categories/appetizer.jpg",
                    ItemCount = 1
                },
                new MenuCategory
                {
                    Mc_Id = 3,
                    Name = "Beverage",
                    Slug = "beverage",
                    ImagePath = "/images/categories/beverage.jpg",
                    ItemCount = 1
                },
                  new MenuCategory
                  {
                      Mc_Id = 4,
                      Name = "Desserts",
                      Slug = "desserts",
                      ImagePath = "/images/categories/desserts.jpg",
                      ItemCount = 1
                  }
            );

            //// Seed Menu Items with fixed CreatedAt values
            //modelBuilder.Entity<MenuItem>().HasData(
            //    new MenuItem
            //    {
            //        M_Id = 1,
            //        Name = "Burger",
            //        Price = 150,
            //        ImagePath = "/images/menu/menu2.jpg",
            //        Rating = 4.5,
            //        ReviewCount = 100,
            //        Mc_Id = 1,
            //        CreatedAt = new DateTime(2025, 1, 1)
            //    },
            //    new MenuItem
            //    {
            //        M_Id = 2,
            //        Name = "Pizza",
            //        Price = 130,
            //        ImagePath = "/images/menu/menu3.jpg",
            //        Rating = 4.7,
            //        ReviewCount = 150,
            //        Mc_Id = 1,
            //        CreatedAt = new DateTime(2025, 1, 2)
            //    },
            //    new MenuItem
            //    {
            //        M_Id = 3,
            //        Name = "Pasta",
            //        Price = 110,
            //        ImagePath = "/images/menu/menu4.jpg",
            //        Rating = 4.0,
            //        ReviewCount = 75,
            //        Mc_Id = 1,
            //        CreatedAt = new DateTime(2025, 1, 3)
            //    },
            //    new MenuItem
            //    {
            //        M_Id = 4,
            //        Name = "Chicken Dumpling",
            //        Price = 150,
            //        ImagePath = "/images/menu/dumplings.jpg",
            //        Rating = 4.3,
            //        ReviewCount = 50,
            //        Mc_Id = 2,
            //        CreatedAt = new DateTime(2025, 1, 4)
            //    },
            //    new MenuItem
            //    {
            //        M_Id = 5,
            //        Name = "Chocolate Milkshake",
            //        Price = 100,
            //        ImagePath = "/images/menu/milkshake.jpg",
            //        Rating = 4.8,
            //        ReviewCount = 120,
            //        Mc_Id = 3,
            //        CreatedAt = new DateTime(2025, 3, 5)
            //    }
            //);

            // Seed example SpecialDeal (optional)
            modelBuilder.Entity<SpecialDeal>()
                .HasData(
                    new SpecialDeal
                    {
                        Id = 1,
                        Title = "Weekend Combo",
                        DiscountPercentage = 20,
                        IsActive = true
                    }
                );
        }
    }
}
