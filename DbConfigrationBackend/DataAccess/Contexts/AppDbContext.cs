using Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Contexts
{
    public class AppDbContext : DbContext
    {
        //public DbSet<ConnectionString> ConnectionStrings { get; set; }
        public virtual DbSet<ConnectionString> ConnectionStrings { get; set; }

    

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }
    } 
}
