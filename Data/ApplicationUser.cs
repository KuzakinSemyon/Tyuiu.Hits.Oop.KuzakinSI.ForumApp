using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ForumApp.Data;

public class ApplicationUser : IdentityUser
{
    [StringLength(80)]
    public string DisplayName { get; set; } = string.Empty;

    public int Reputation { get; set; } = 0;

    public bool IsModerator { get; set; } = false;
}
