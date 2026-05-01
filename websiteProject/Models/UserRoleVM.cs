namespace websiteProject.Models
{
    public class UserRoleVM
    {
       public string UserID  { get; set; }
        public string Email { get; set; }

        public List<RoleCheackboxVM> Roles { get; set; } = new();
    }

   
}
