using Microsoft.AspNetCore.Identity;

namespace Eventify.Models;

public class ApplicationUser : IdentityUser
{
    public string? Name { get; set; }
    public string? Program { get; set; }
    public string? Year { get; set; }
}

