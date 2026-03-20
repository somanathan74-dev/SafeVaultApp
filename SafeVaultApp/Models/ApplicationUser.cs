using Microsoft.AspNetCore.Identity;

namespace SafeVaultApp.Models;

public class ApplicationUser : IdentityUser
{
    public string Role { get; set; }
}
