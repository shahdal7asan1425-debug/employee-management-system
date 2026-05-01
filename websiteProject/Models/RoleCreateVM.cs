using System.ComponentModel.DataAnnotations;

namespace websiteProject.Models
{
    public class RoleCreateVM
    {
        [Required (ErrorMessage="Required Field")]
        [Display (Name ="Role Name")]
        [StringLength(20,ErrorMessage ="Max Charecters")]
        public string Role_Name { get; set; }

    }
}
