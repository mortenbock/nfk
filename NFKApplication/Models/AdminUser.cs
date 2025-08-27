using System.ComponentModel.DataAnnotations;

namespace NFKApplication.Models
{
    public class AdminUser
    {
        [Key]
        public string Username { get; set; }
        //SecureString?
        public string Password { get; set; }
    }
}
