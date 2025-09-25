using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ikea.DAl.Models.Department
{
    public class Department:BaseEntity
    {
        [Required]
        [Column(TypeName = "varchar(20)")]   // Correct spelling, not vaechar
        public string Name { get; set; }

        [Column(TypeName = "nvarchar(max)")] // Optional (default EF mapping is nvarchar(max))
        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "varchar(20)")]   // Correct spelling
        public string Code { get; set; }
    }
}
