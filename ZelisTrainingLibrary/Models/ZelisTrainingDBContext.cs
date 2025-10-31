using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace ZelisTrainingLibrary.Models
{
    public class ZelisTrainingDBContext : DbContext
    {
        public ZelisTrainingDBContext()
        {

        }

        public ZelisTrainingDBContext(DbContextOptions<ZelisTrainingDBContext> options) : base(options)
        {

        }


        public virtual DbSet<Employee> Employees { get; set; }

        public virtual DbSet<Technology> Technologies { get; set; }

        public virtual DbSet<Trainee> Trainees { get; set; }

        public virtual DbSet<Training> Trainings { get; set; }

        public virtual DbSet<Trainer> Trainers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("data source=(localdb)\\MSSQLLocalDB; database=ZelisTrainingEFDB; integrated security=true");
        }
    }
}
