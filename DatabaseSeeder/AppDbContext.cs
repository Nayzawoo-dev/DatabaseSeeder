using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseSeeder
{
    public class AppDbContext : DbContext
    {
        public DbSet<Customer> customers {  get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DELL;Database=API;User Id=SA;Password=root;TrustServerCertificate=true;");
        }
    }
}
