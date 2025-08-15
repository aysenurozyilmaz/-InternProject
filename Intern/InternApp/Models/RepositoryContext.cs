using System.Net.Http.Headers;
using InternApp.Models;
using Microsoft.EntityFrameworkCore;

public class RepositoryContext : DbContext
{
    public DbSet<List> Lists { get; set; }
    public object InternApplications { get; internal set; }

    public RepositoryContext(DbContextOptions<RepositoryContext> options)
        : base(options)
    {
    }
}
       