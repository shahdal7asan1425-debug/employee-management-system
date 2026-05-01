using System.ComponentModel.DataAnnotations;

namespace websiteProject.Models
{
    public class VW_User_Account
    {
        [Display(Name ="User Name")]
        public string User_Name { get; set; }

        
        [EmailAddress (ErrorMessage ="this Email required")]
        [Required(ErrorMessage = "required Field")]
        [Display(Name = "User Email")]

        public string User_Email { get; set; }

        [Required(ErrorMessage = "required Field")]
        [Display(Name = "User Password")]
        [DataType(DataType.Password)]
        public string User_Password { get; set; }

        [Required(ErrorMessage = "required Field")]
        [Display(Name = "User Confirm Password")]
        [DataType(DataType.Password)]
        [Compare("User_Password",ErrorMessage ="The pass dont match the confirm Pass")]
        public string Confirm_Password { get; set; }

    }
}
