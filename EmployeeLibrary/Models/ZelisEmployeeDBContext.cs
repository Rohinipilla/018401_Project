using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLibrary.Models
{
    public class ZelisEmployeeDBContext:DbContext
    {
        public ZelisEmployeeDBContext()
        {
            
        }

        public ZelisEmployeeDBContext(DbContextOptions<ZelisEmployeeDBContext> options):base(options) 
        {
            
        }

        public virtual DbSet<Employee> Employees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("data source=(localdb)\\MSSQLLocalDB; database=ZelisEmployeeEFDB; integrated security=true");
        }

    }
}
