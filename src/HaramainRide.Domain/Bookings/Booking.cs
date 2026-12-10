using HaramainRide.Domain.Common;
using HaramainRide.Domain.Enums;
using HaramainRide.Domain.Fleet;
using HaramainRide.Domain.Partners;

namespace HaramainRide.Domain.Bookings;

public sealed class Booking : SoftDeleteEntity
{
    public string Reference { get; set; } = "";
    public string? UserId { get; set; }
    public Guid? FleetVehicleId { get; set; }
    public FleetVehicle? FleetVehicle { get; set; }
    public string PickupCity { get; set; } = "";
    public string PickupLocation { get; set; } = "";
    public string DropoffCity { get; set; } = "";
    public string DropoffLocation { get; set; } = "";
    public PickupType PickupType { get; set; }
    public JourneyType JourneyType { get; set; }
    public DateOnly PickupDate { get; set; }
    public TimeOnly PickupTime { get; set; }
    public DateOnly? ReturnDate { get; set; }
    public string FlightNumber { get; set; } = "";
    public string HotelName { get; set; } = "";
    public int Adults { get; set; }
    public int Children { get; set; }
    public int Infants { get; set; }
    public int Luggage { get; set; }
    public string SpecialRequirements { get; set; } = "";
    public string VehicleName { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Country { get; set; } = "";
    public string DialCode { get; set; } = "";
    public string Mobile { get; set; } = "";
    public string WhatsAppNumber { get; set; } = "";
    public string Email { get; set; } = "";
    public string PreferredLanguage { get; set; } = "en";
    public string Notes { get; set; } = "";
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public Guid? PartnerId { get; set; }
    public TransportPartner? Partner { get; set; }
    public Guid? DriverId { get; set; }
    public Driver? Driver { get; set; }
    public decimal? QuotedPrice { get; set; }
    public string Currency { get; set; } = "SAR";
    public bool CancellationRequested { get; set; }
    public string ModificationNote { get; set; } = "";
    public List<BookingStatusHistory> StatusHistory { get; set; } = [];
}

public sealed class BookingStatusHistory : Entity
{
    public Guid BookingId { get; set; }
    public Booking? Booking { get; set; }
    public BookingStatus? OldStatus { get; set; }
    public BookingStatus NewStatus { get; set; }
    public string? ChangedByUserId { get; set; }
    public string Note { get; set; } = "";
}
