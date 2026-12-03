using KayesAhmed_Lab2.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KayesAhmed_Lab2.Data
{
    // Main database context for the QuTech SaaS Administration System.
    // IdentityDbContext adds authentication tables for administrator login.
    public class QuTechDbContext : IdentityDbContext<ApplicationUser>
    {
        // Constructor
        public QuTechDbContext(DbContextOptions<QuTechDbContext> options)
            : base(options)
        {
        }

        // ==========================================
        // DATABASE TABLES
        // ==========================================

        // Customers
        public DbSet<Customer> Customers { get; set; }

        // Administrators (existing business model)
        public DbSet<Administrator> Administrators { get; set; }

        // Customer billing information
        public DbSet<BillingProfile> BillingProfiles { get; set; }

        // Subscription plans
        public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }

        // Customer subscriptions
        public DbSet<Subscription> Subscriptions { get; set; }

        // Available software modules
        public DbSet<Module> Modules { get; set; }

        // Many-to-many relationship table
        public DbSet<SubscriptionModule> SubscriptionModules { get; set; }

        // Invoices
        public DbSet<Invoice> Invoices { get; set; }

        // Audit logs
        public DbSet<AuditLog> AuditLogs { get; set; }


        // ==========================================
        // DATABASE RELATIONSHIPS
        // ==========================================

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // IMPORTANT:
            // Configure ASP.NET Core Identity tables.
            base.OnModelCreating(modelBuilder);


            // ======================================
            // PRIMARY KEYS
            // ======================================

            modelBuilder.Entity<Customer>()
                .HasKey(c => c.CustomerId);

            modelBuilder.Entity<Administrator>()
                .HasKey(a => a.AdministratorId);

            modelBuilder.Entity<BillingProfile>()
                .HasKey(b => b.BillingProfileId);

            modelBuilder.Entity<SubscriptionPlan>()
                .HasKey(p => p.SubscriptionPlanId);

            modelBuilder.Entity<Subscription>()
                .HasKey(s => s.SubscriptionId);

            modelBuilder.Entity<Module>()
                .HasKey(m => m.ModuleId);

            modelBuilder.Entity<SubscriptionModule>()
                .HasKey(sm => sm.SubscriptionModuleId);

            modelBuilder.Entity<Invoice>()
                .HasKey(i => i.InvoiceId);


            // ======================================
            // ONE-TO-ONE RELATIONSHIP
            // Customer <-> BillingProfile
            // ======================================

            modelBuilder.Entity<Customer>()
                .HasOne(c => c.BillingProfile)
                .WithOne(b => b.Customer)
                .HasForeignKey<BillingProfile>(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);


            // ======================================
            // ONE-TO-MANY RELATIONSHIP
            // Customer -> Subscriptions
            // ======================================

            modelBuilder.Entity<Customer>()
                .HasMany(c => c.Subscriptions)
                .WithOne(s => s.Customer)
                .HasForeignKey(s => s.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);


            // ======================================
            // ONE-TO-MANY RELATIONSHIP
            // SubscriptionPlan -> Subscriptions
            // ======================================

            modelBuilder.Entity<SubscriptionPlan>()
                .HasMany(p => p.Subscriptions)
                .WithOne(s => s.SubscriptionPlan)
                .HasForeignKey(s => s.SubscriptionPlanId)
                .OnDelete(DeleteBehavior.Restrict);


            // ======================================
            // ONE-TO-MANY RELATIONSHIP
            // Subscription -> Invoices
            // ======================================

            modelBuilder.Entity<Subscription>()
                .HasMany(s => s.Invoices)
                .WithOne(i => i.Subscription)
                .HasForeignKey(i => i.SubscriptionId)
                .OnDelete(DeleteBehavior.Restrict);


            // ======================================
            // MANY-TO-MANY RELATIONSHIP
            // Subscription <-> Module
            // Through SubscriptionModule
            // ======================================

            modelBuilder.Entity<SubscriptionModule>()
                .HasOne(sm => sm.Subscription)
                .WithMany(s => s.SubscriptionModules)
                .HasForeignKey(sm => sm.SubscriptionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SubscriptionModule>()
                .HasOne(sm => sm.Module)
                .WithMany(m => m.SubscriptionModules)
                .HasForeignKey(sm => sm.ModuleId)
                .OnDelete(DeleteBehavior.Restrict);


            // ======================================
            // UNIQUE CONSTRAINTS
            // ======================================

            // Prevent assigning the same module
            // to the same subscription more than once.
            modelBuilder.Entity<SubscriptionModule>()
                .HasIndex(sm => new
                {
                    sm.SubscriptionId,
                    sm.ModuleId
                })
                .IsUnique();


            // Prevent duplicate invoice numbers.
            modelBuilder.Entity<Invoice>()
                .HasIndex(i => i.InvoiceNumber)
                .IsUnique();


            // ======================================
            // DECIMAL PRECISION
            // ======================================

            modelBuilder.Entity<SubscriptionPlan>()
                .Property(p => p.PricePerUser)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Module>()
                .Property(m => m.MonthlyPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Invoice>()
                .Property(i => i.Amount)
                .HasPrecision(18, 2);
        }
    }
}