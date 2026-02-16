using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace RESTComputer.Model
{
    public class ComputersDbContext : DbContext
    {
        public ComputersDbContext(DbContextOptions<ComputersDbContext> options) : base(options)
        {
        }
        public DbSet<Computer> Computer { get; set; }
    }
}
