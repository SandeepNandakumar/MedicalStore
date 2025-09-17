using Microsoft.EntityFrameworkCore;
using MedicalStore.Models;

namespace MedicalStore.DBContext
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
        {
        }

        public DbSet<Register> Users { get; set; }
        public DbSet<Medicine> Medicines { get; set; }
    }
}