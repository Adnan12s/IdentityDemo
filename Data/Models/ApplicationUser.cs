using Microsoft.AspNetCore.Identity;

namespace IdentityDemo.Data.Models
{
    public class ApplicationUser : IdentityUser
    {
        public int UserID { get; set; }   
        public int UserType { get; set; } 
        public int CompanyId { get; set; }
    }
}
