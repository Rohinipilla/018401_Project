using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZelisTrainingLibrary.Models
{
    [Table("Employee")]
    public partial class Employee
    {
        [Key]
        [Column(TypeName = "char(6)")]
        public string EmpId { get; set; } = null!;

        public virtual ICollection<Trainee>? Trainee { get; set; } = new List<Trainee>();
    }
}
