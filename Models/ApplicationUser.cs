using Microsoft.AspNetCore.Identity;

namespace Bookshelf.Models;

public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime? DateCreated { get; set; }
    public string? Provider { get; set; }
}

