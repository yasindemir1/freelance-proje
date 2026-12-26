using Microsoft.EntityFrameworkCore;


namespace test01.Models
{


    public class IhaleDbContext : DbContext
    {

        public IhaleDbContext(DbContextOptions<IhaleDbContext> options) : base(options) { }

        public DbSet<Ihale> Ihaleler { get; set; }
        public DbSet<Teklif> Teklifler { get; set; }

        public DbSet<kullanici> Kullanicilar { get; set; }

    }

}