using Microsoft.AspNetCore.Identity;

namespace HaramainRide.Infrastructure.Identity;

public sealed class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = "";
    public string PreferredLanguage { get; set; } = "en";
    public string Country { get; set; } = "";
    public string DialCode { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
