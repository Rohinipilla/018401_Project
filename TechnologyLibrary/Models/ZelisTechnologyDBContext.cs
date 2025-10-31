using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace TechnologyLibrary.Models
{
    public class ZelisTechnologyDBContext:DbContext
    {
        public ZelisTechnologyDBContext()
        {
            
        }
        public ZelisTechnologyDBContext(DbContextOptions<ZelisTechnologyDBContext> options) : base(options)
        {

        }

        public virtual DbSet<Technology> Technologies { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("data source=(localdb)\\MSSQLLocalDB; database=ZelisTechnologyEFDB; integrated security=true");
        }
    }
}
