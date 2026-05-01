using System.ComponentModel.DataAnnotations;

namespace websiteProject.Models
{
    public class VW_Login
    {
       [EmailAddress (ErrorMessage ="this Email required")]
        [Required(ErrorMessage = "required Field")]
        [Display(Name = "User Email")]

        public string User_Email { get; set; }

        [Required(ErrorMessage = "required Field")]
        [Display(Name = "User Password")]
        [DataType(DataType.Password)]
        public string User_Password { get; set; }
    }
}
