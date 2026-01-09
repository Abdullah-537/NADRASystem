using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<CitizenModel> Citizens { get; set; }
    public DbSet<DepartmentModel> Departments { get; set; }
    public DbSet<CitizenUpdateRequestModel> CitizenUpdateRequests { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Make CNIC unique
        builder.Entity<CitizenModel>()
            .HasIndex(c => c.CNIC)
            .IsUnique();
    }
}