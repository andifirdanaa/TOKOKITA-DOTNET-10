using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TokoKita.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;
}