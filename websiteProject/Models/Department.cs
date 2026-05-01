using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace websiteProject.Models
{
    public class Department
    {
        [Key]
        public int Dep_Id { get; set; }

        [Required(ErrorMessage = "Department name is required")]
        public string Department_Name { get; set; }

        public bool IA_Active { get; set; } = true;

        [ValidateNever]
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}