using Microsoft.EntityFrameworkCore;
using Mitgliederverwaltung.Models;

namespace Mitgliederverwaltung.Models
{
    public class MitgliederDbContext : DbContext
    {
        public MitgliederDbContext(DbContextOptions<MitgliederDbContext> options) : base(options)
        {
            
        }

        public DbSet<Mitglied> Mitglied { get; set; }
        
    }
}
