using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PrestaYa.Developer.Model;

namespace PrestaYa.Developer.Data
{
    public class AppDbContext : DbContext
    {
        // Constructor that takes DbContextOptions and passes it to the base class
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // DbSet for ClientModel, which represents the Clients table in the database
        public DbSet<ClientModel> ClientDB => Set<ClientModel>();
        public DbSet<LoanModel> LoanDB => Set<LoanModel>();
        public DbSet<PaymentModel> PaymentDB => Set<PaymentModel>();
        public DbSet<LoanSearchResult> LSR => Set<LoanSearchResult>();
        public DbSet<SearchPayments> SP => Set<SearchPayments>();

        // THIS IS IMPORTANT: This method is used to configure the model and its relationships
        // i use this for use the procedure from SQL Server
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<LoanSearchResult>().HasNoKey();
            modelBuilder.Entity<SearchPayments>().HasNoKey();

        }
    }
}
