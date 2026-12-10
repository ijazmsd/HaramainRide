using HaramainRide.Domain.Common;
using HaramainRide.Domain.Enums;

namespace HaramainRide.Domain.Operations;

public sealed class PaymentRecord : Entity
{
    public Guid BookingId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "SAR";
    public string Provider { get; set; } = "";
    public string ProviderReference { get; set; } = "";
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string Note { get; set; } = "";
}

public sealed class RefundRecord : Entity
{
    public Guid PaymentId { get; set; }
    public PaymentRecord? Payment { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "SAR";
    public string Reason { get; set; } = "";
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
}

public sealed class CommissionRecord : Entity
{
    public Guid BookingId { get; set; }
    public Guid PartnerId { get; set; }
    public decimal PartnerCost { get; set; }
    public decimal SellingPrice { get; set; }
    public decimal CommissionAmount { get; set; }
    public string Currency { get; set; } = "SAR";
    public string Note { get; set; } = "";
}

public sealed class AuditLog : Entity
{
    public string? UserId { get; set; }
    public string Action { get; set; } = "";
    public string EntityName { get; set; } = "";
    public string EntityId { get; set; } = "";
    public string Detail { get; set; } = "";
}

public sealed class WhatsAppSetting
{
    public int Id { get; set; } = 1;
    public string BusinessNumber { get; set; } = "";
    public string WelcomeMessage { get; set; } = "";
    public string BookingIntro { get; set; } = "";
    public string SupportMessage { get; set; } = "";
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public sealed class WebsiteSetting
{
    public int Id { get; set; } = 1;
    public string CompanyName { get; set; } = "Haramain Ride";
    public string Tagline { get; set; } = "Your Journey, Our Responsibility.";
    public string ContactEmail { get; set; } = "";
    public string FacebookUrl { get; set; } = "";
    public string InstagramUrl { get; set; } = "";
    public string TikTokUrl { get; set; } = "";
    public string YouTubeUrl { get; set; } = "";
    public string LinkedInUrl { get; set; } = "";
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public sealed class CustomerProfile : Entity
{
    public string UserId { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Country { get; set; } = "";
    public string DialCode { get; set; } = "";
    public string Mobile { get; set; } = "";
    public string PreferredLanguage { get; set; } = "en";
}

public sealed class RefreshToken
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = "";
    public string TokenHash { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? RevokedAt { get; set; }
}
