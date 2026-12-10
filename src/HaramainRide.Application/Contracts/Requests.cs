using HaramainRide.Domain.Enums;

namespace HaramainRide.Application.Contracts;

public sealed record RegisterRequest(string FullName, string Email, string Password, string PreferredLanguage);
public sealed record LoginRequest(string Email, string Password);
public sealed record RefreshRequest(string RefreshToken);
public sealed record AuthResponse(string AccessToken, string RefreshToken, DateTime AccessTokenExpiresAt, string Role, string FullName, string Email);

public sealed record BookingRequest(
    Guid? FleetVehicleId,
    string PickupCity,
    string PickupLocation,
    string DropoffCity,
    string DropoffLocation,
    PickupType PickupType,
    JourneyType JourneyType,
    DateOnly PickupDate,
    TimeOnly PickupTime,
    DateOnly? ReturnDate,
    string? FlightNumber,
    string? HotelName,
    int Adults,
    int Children,
    int Infants,
    int Luggage,
    string? SpecialRequirements,
    string FullName,
    string Country,
    string DialCode,
    string Mobile,
    string? WhatsAppNumber,
    string Email,
    string? PreferredLanguage,
    string? Notes);

public sealed record BookingResponse(
    Guid Id,
    string Reference,
    string Status,
    string VehicleName,
    string PickupCity,
    string PickupLocation,
    string DropoffCity,
    string DropoffLocation,
    DateOnly PickupDate,
    TimeOnly PickupTime,
    int Adults,
    int Children,
    int Infants,
    int Luggage,
    decimal? QuotedPrice,
    string Currency,
    bool CancellationRequested,
    string FullName,
    string Email,
    DateTime CreatedAt);

public sealed record BookingStatusRequest(BookingStatus Status, Guid? PartnerId, Guid? DriverId, decimal? QuotedPrice, string? Note);
public sealed record CancellationRequest(string Note);

public sealed record VehicleResponse(
    Guid Id,
    string Slug,
    string Name,
    string Brand,
    string Model,
    string Category,
    int PassengerMin,
    int PassengerMax,
    int? LuggageCapacity,
    string Description,
    string SuitableFor,
    string ExteriorImage,
    IReadOnlyList<string> InteriorImages,
    IReadOnlyList<string> Features,
    IReadOnlyList<ImageCredit> Credits,
    decimal? StartingPrice,
    bool IsActive,
    int DisplayOrder);

public sealed record ImageCredit(string Label, string Author, string License, string Source);

public sealed record VehicleWriteRequest(
    string Slug,
    string Name,
    string Brand,
    string Model,
    string Category,
    int PassengerMin,
    int PassengerMax,
    int? LuggageCapacity,
    string Description,
    string SuitableFor,
    string ExteriorImage,
    IReadOnlyList<string> InteriorImages,
    IReadOnlyList<string> Features,
    decimal? StartingPrice,
    bool IsActive,
    int DisplayOrder);

public sealed record CityResponse(Guid Id, string Name, bool IsActive, int DisplayOrder);
public sealed record CityWriteRequest(string Name, bool IsActive, int DisplayOrder);
public sealed record RouteResponse(Guid Id, string Name, string Slug, string FromCity, string ToCity, string Summary, decimal? PublishedFromPrice);
public sealed record RouteWriteRequest(string Name, string Slug, string FromCity, string ToCity, string Summary, bool IsActive);
public sealed record PriceWriteRequest(Guid RouteId, string VehicleCategory, decimal? PartnerCost, decimal? SellingPrice, bool Published, string? SeasonalNote);
public sealed record PriceResponse(Guid Id, Guid RouteId, string VehicleCategory, decimal? PartnerCost, decimal? SellingPrice, bool Published, string SeasonalNote);

public sealed record PartnerWriteRequest(
    string CompanyName,
    string CommercialRegistration,
    string TgaLicence,
    string ContactPerson,
    string Mobile,
    string Email,
    string ServiceCities,
    string VehicleCategories,
    PartnerStatus VerificationStatus,
    string Notes);

public sealed record PartnerResponse(
    Guid Id,
    string CompanyName,
    string CommercialRegistration,
    string TgaLicence,
    string ContactPerson,
    string Mobile,
    string Email,
    string ServiceCities,
    string VehicleCategories,
    string VerificationStatus,
    string Notes);

public sealed record DriverWriteRequest(Guid PartnerId, string FullName, string Mobile, string LicenceNumber, bool LicenceVerified);
public sealed record DriverResponse(Guid Id, Guid PartnerId, string FullName, string Mobile, string LicenceNumber, bool LicenceVerified);

public sealed record WhatsAppResponse(string BusinessNumber, string WelcomeMessage, string BookingIntro, string SupportMessage);
public sealed record WebsiteResponse(string CompanyName, string Tagline, string ContactEmail, string FacebookUrl, string InstagramUrl, string TikTokUrl, string YouTubeUrl, string LinkedInUrl);
public sealed record PaymentWriteRequest(Guid BookingId, decimal Amount, string Currency, string Provider, string ProviderReference, string Note);
public sealed record PaymentResponse(Guid Id, Guid BookingId, decimal Amount, string Currency, string Provider, string Status, string ProviderReference, string Note);
public sealed record RefundWriteRequest(Guid PaymentId, decimal Amount, string Reason);
public sealed record CommissionWriteRequest(Guid BookingId, Guid PartnerId, decimal PartnerCost, decimal SellingPrice, string Note);
public sealed record CommissionResponse(Guid Id, Guid BookingId, Guid PartnerId, decimal PartnerCost, decimal SellingPrice, decimal CommissionAmount, string Currency);
public sealed record AuditResponse(Guid Id, string? UserId, string Action, string EntityName, string EntityId, string Detail, DateTime CreatedAt);
public sealed record DashboardStats(int TotalBookings, int Pending, int Confirmed, int Completed, int Cancelled, decimal QuotedTotal, int Partners, int Customers);
public sealed record CustomerResponse(string UserId, string FullName, string Email, string Country, string Mobile, string PreferredLanguage);
