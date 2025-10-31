using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace TrainerLibrary.Models
{
    public class ZelisTrainerDBContext : DbContext
    {
        public ZelisTrainerDBContext()
        {

        }
        public ZelisTrainerDBContext(DbContextOptions<ZelisTrainerDBContext> options) : base(options)
        {

        }

        public virtual DbSet<Trainer> Trainers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("data source=(localdb)\\MSSQLLocalDB; database=ZelisTrainerEFDB; integrated security=true");
        }
    }
}
