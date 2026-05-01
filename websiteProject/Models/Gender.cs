using System.ComponentModel.DataAnnotations;

namespace websiteProject.Models
{
    public class Gender
    {
        [Key]
        public  int Gender_ID { get; set; }

        public string Gender_Name { get; set; }

        public ICollection<Employee> Employees { get; set; }   
    }
}
