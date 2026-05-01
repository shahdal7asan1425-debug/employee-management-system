using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace websiteProject.Models
{
    public class EmployeeVM
    {
        [Key]
        public int Employee_Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        public string Jop_Description { get; set; }
    }
}
