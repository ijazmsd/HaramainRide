using HaramainRide.Domain.Common;
using HaramainRide.Domain.Enums;

namespace HaramainRide.Domain.Partners;

public sealed class TransportPartner : SoftDeleteEntity
{
    public string CompanyName { get; set; } = "";
    public string CommercialRegistration { get; set; } = "";
    public string TgaLicence { get; set; } = "";
    public string ContactPerson { get; set; } = "";
    public string Mobile { get; set; } = "";
    public string Email { get; set; } = "";
    public string ServiceCities { get; set; } = "";
    public string VehicleCategories { get; set; } = "";
    public PartnerStatus VerificationStatus { get; set; } = PartnerStatus.PendingVerification;
    public string Notes { get; set; } = "";
    public string? UserId { get; set; }
    public List<PartnerDocument> Documents { get; set; } = [];
    public List<Driver> Drivers { get; set; } = [];
}

public sealed class PartnerDocument : Entity
{
    public Guid PartnerId { get; set; }
    public TransportPartner? Partner { get; set; }
    public string FileName { get; set; } = "";
    public string StoredPath { get; set; } = "";
    public string ContentType { get; set; } = "";
    public long SizeBytes { get; set; }
}

public sealed class Driver : SoftDeleteEntity
{
    public Guid PartnerId { get; set; }
    public TransportPartner? Partner { get; set; }
    public string FullName { get; set; } = "";
    public string Mobile { get; set; } = "";
    public string LicenceNumber { get; set; } = "";
    public bool LicenceVerified { get; set; }
}
