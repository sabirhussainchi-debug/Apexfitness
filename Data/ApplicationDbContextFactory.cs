using ApexFitness.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ApexFitness.Data
{
    // Used ONLY by 'dotnet ef' / Package Manager Console commands (migrations,
    // update-database) — never called by the running app itself. It gives the
    // EF CLI a simple, direct way to build ApplicationDbContext without having
    // to execute Program.cs (which can fail at design-time for various reasons,
    // e.g. our SeedData call needing a database that doesn't exist yet).
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

            // Same connection string as appsettings.json — keep these in sync.
            optionsBuilder.UseSqlServer(
                "Server=GHOST\\SQLEXPRESS;Database=ApexFitnessDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true");

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
