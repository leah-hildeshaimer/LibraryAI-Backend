using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LibraryProject.Data
{
    public class LibraryContextFactory : IDesignTimeDbContextFactory<LibraryContext>
    {
        public LibraryContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<LibraryContext>();
            optionsBuilder.UseSqlServer(
                "Server = (localdb)\\mssqllocaldb; Database = LibraryDB; Trusted_Connection = True; TrustServerCertificate = True"
                );

            return new LibraryContext(optionsBuilder.Options);
        }
    }
}