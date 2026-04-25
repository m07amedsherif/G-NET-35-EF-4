using G_NET_35_EF_4.Models;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public DbSet<Branch> Branches { get; set; }
    public DbSet<Manager> Managers { get; set; }
    public DbSet<Account> Accounts { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<CustomersAccounts> CustomersAccounts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=.;Database=BankDb;Trusted_Connection=True;TrustServerCertificate=True;"
        );
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Branch
        modelBuilder.Entity<Branch>()
            .HasKey(b => b.Code);

        modelBuilder.Entity<Branch>()
            .Property(b => b.Code)
            .HasMaxLength(20);

        modelBuilder.Entity<Branch>()
            .HasOne(b => b.Manager)
            .WithOne(m => m.Branch)
            .HasForeignKey<Branch>(b => b.ManagerId);

        // Manager
        modelBuilder.Entity<Manager>()
            .HasKey(m => m.Id);

        modelBuilder.Entity<Manager>().Property(m => m.HireDate).HasColumnType("date");

        // Account
        modelBuilder.Entity<Account>()
            .HasKey(a => a.AccountNumber);

        modelBuilder.Entity<Account>()
            .Property(a => a.AccountNumber)
            .HasMaxLength(30);

        modelBuilder.Entity<Account>()
            .Property(a => a.CurrentBalance)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Account>()
            .HasOne(a => a.Branch)
            .WithMany(b => b.Accounts)
            .HasForeignKey(a => a.BranchCode);

        // Customer
        modelBuilder.Entity<Customer>()
            .HasKey(c => c.Id);

        // Transaction
        modelBuilder.Entity<Transaction>()
            .HasKey(t => t.TransactionNumber);

        modelBuilder.Entity<Transaction>()
            .Property(t => t.TransactionNumber)
            .HasMaxLength(30);

        modelBuilder.Entity<Transaction>()
            .Property(t => t.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Transaction>()
            .HasOne(t => t.Account)
            .WithMany(a => a.Transactions)
            .HasForeignKey(t => t.AccountNumber);

        // CustomerAccount Many-to-Many with attributes
        modelBuilder.Entity<CustomersAccounts>()
            .HasKey(ac => new { ac.AccountNumber, ac.CustomerId });

        modelBuilder.Entity<CustomersAccounts>()
            .HasOne(ac => ac.Account)
            .WithMany(a => a._CustomersAccounts)
            .HasForeignKey(ac => ac.AccountNumber);

        modelBuilder.Entity<CustomersAccounts>()
            .HasOne(ac => ac.Customer)
            .WithMany(c => c._CustomersAccounts)
            .HasForeignKey(ac => ac.CustomerId);
    }
}