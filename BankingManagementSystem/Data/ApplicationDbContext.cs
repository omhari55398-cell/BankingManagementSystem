using BankingManagementSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BankingManagementSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<BankAccount> BankAccounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<BankAccount>()
                .HasIndex(x => x.AccountNumber)
                .IsUnique();

            builder.Entity<BankAccount>()
                .Property(x => x.Balance)
                .HasPrecision(18, 2);

            builder.Entity<Transaction>()
                .Property(x => x.Amount)
                .HasPrecision(18, 2);

            builder.Entity<Transaction>()
                .Property(x => x.BalanceAfterTransaction)
                .HasPrecision(18, 2);
        }
    }
}