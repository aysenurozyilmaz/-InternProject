using Microsoft.EntityFrameworkCore;
using InternApi.Models;

namespace InternApi.Repositories
{
    public class RepositoryContext : DbContext
    {
        public RepositoryContext(DbContextOptions<RepositoryContext> options)
            : base(options)
        {
        }

        
        public DbSet<Listsdb> Listsdbs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            modelBuilder.Entity<Listsdb>().ToTable("Listsdb");
        }
    }
}
