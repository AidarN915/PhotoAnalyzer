using Microsoft.EntityFrameworkCore;

namespace Photo360.Model
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
        {
                
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Issue>()
                .HasOne(x => x.PhotoAnalyzeResult)
                .WithMany(x => x.Issues)
                .HasForeignKey(x => x.PhotoAnalyzeResultId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PhotoAnalyzeResult>()
                .HasOne(x => x.Project)
                .WithMany(x => x.PhotoAnalyzeResults)
                .HasForeignKey(x => x.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<InvoiceGood>()
                .HasOne(x => x.Invoice)
                .WithMany(x => x.InvoiceGoods)
                .HasForeignKey(x => x.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Invoice>()
                .HasOne(x => x.Project)
                .WithMany(x => x.Invoices)
                .HasForeignKey(x => x.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        }
        public DbSet<PhotoAnalyzeResult> PhotoAnalyzeResults { get; set; } 
        public DbSet<Issue> Issues {  get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceGood> InvoiceGoods { get; set; }
    }
}
