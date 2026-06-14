namespace E_project.Models
{
    public class UserChangePassword
    {
        public string OldPassword { get; set; }  // used to verify current password
        public string PasswordHash { get; set; } // new password will update PasswordHash column

    }
}
