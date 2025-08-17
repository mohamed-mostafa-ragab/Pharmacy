using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Models;

namespace Pharmacy.Models
{
    public class AppDbContext : IdentityDbContext<emp>
    {
        public AppDbContext() : base()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=db21421.public.databaseasp.net; Database=db21421; User Id=db21421; Password=K_s3-k2LS=n6; Encrypt=False; MultipleActiveResultSets=True;");
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }

        public DbSet<emp> emps { get; set; }
        public DbSet<Med> Medicines { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Invoice> invoices { get; set; }
        public DbSet<InvoiceItem> InvoiceItems { get; set; }
        public DbSet<MedicineStock> MedicineStocks { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Customer> Customers { get; set; }

    

     
    }
}