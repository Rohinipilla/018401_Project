using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrainerLibrary.Models
{
    public class TypeValidation
    {
        public static ValidationResult IsValidType(string type)
        {
            if (type == "E" || type == "I")
            {
                return ValidationResult.Success;
            }
            else
            {
                return new ValidationResult("Invalid Type Level");
            }
        }
    }
    [Table("Trainer")]
    public class Trainer
    {
        [Key]
        [Column(TypeName = "char(6)")]
        public string TrainerId { get; set; }

        [Column(TypeName = "varchar(30)")]
        public string TrainerName { get; set; }

        [Column(TypeName = "char(1)")]
        [CustomValidation(typeof(TypeValidation), "IsValidType")]
        public string Type { get; set; }

        [Column(TypeName = "varchar(40)")]
        public string Email { get; set; }

        [Column(TypeName = "char(10)")]
        public string Phone { get; set; }


    }
}
