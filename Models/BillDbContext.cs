using Microsoft.EntityFrameworkCore;

namespace BillingMaharashtraAutos.Models
{
    public class BillDbContext:DbContext
    {
        public BillDbContext(DbContextOptions<BillDbContext> options):base(options) 
        {
            
        }
        public DbSet<Bill> Bills { get; set; }
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.Entity<Bill>(entity =>
        //    {
        //        entity.Property(e => e.Commission).HasColumnType("decimal(18,2)");
        //        entity.Property(e => e.DecidedAmount).HasColumnType("decimal(18,2)");
        //        entity.Property(e => e.RemainingAmount).HasColumnType("decimal(18,2)");
        //        entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
        //        entity.Property(e => e.TransferCharges).HasColumnType("decimal(18,2)");
        //        entity.Property(e => e.AdvanceAmount).HasColumnType("decimal(18,2)");
        //    });
        //}
    }
}
