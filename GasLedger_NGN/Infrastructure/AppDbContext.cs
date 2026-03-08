using GasLedger_NGN.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GasLedger_NGN.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<Product> Products {  get; set; }
        public DbSet<Supply> Supplies {  get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<Receipt> Receipts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            modelBuilder.Entity<Product>().HasQueryFilter(p => !p.IsDeleted); 
            modelBuilder.Entity<Customer>().HasQueryFilter(c =>  !c.IsDeleted);
            modelBuilder.Entity<Supply>().HasQueryFilter(s =>  !s.IsDeleted);
            modelBuilder.Entity<Sale>().HasQueryFilter(s =>  !s.IsDeleted);
        }
    }
}
