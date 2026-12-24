using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using MedicalStore.Models;

namespace MedicalStore.DBContext
{
    // This context connects the application's data models to the database.
    // IdentityDbContext adds the tables and features ASP.NET Core Identity needs for User accounts.
    public class MedicalStoreContext : IdentityDbContext<User>
    {
        public MedicalStoreContext(DbContextOptions<MedicalStoreContext> options)
            : base(options)
        {
        }

        // EF Core uses this set to read and save medicine records in the database.
        public DbSet<Medicine> Medicines { get; set; } = null!;

        // EF Core uses this set to read and save Sale records in the database.
        public DbSet<Sale> Sales { get; set; } = null!;
    }
}
