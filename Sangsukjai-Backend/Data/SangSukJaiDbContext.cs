using Microsoft.EntityFrameworkCore;

namespace Sangsukjai_Backend.Data
{
    public class SangSukJaiDbContext : DbContext
    {
        public SangSukJaiDbContext(DbContextOptions<SangSukJaiDbContext> options)
            : base(options) { }

        // ตัวอย่างการเพิ่ม DbSet
        // public DbSet<Patient> Patients { get; set; }
    }
}