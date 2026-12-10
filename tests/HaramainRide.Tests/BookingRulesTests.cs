using HaramainRide.Domain.Rules;
using Xunit;

namespace HaramainRide.Tests;

public class BookingRulesTests
{
    [Fact]
    public void Reference_uses_hr_prefix_and_six_characters()
    {
        var reference = BookingReference.Create();
        Assert.StartsWith("HR-", reference);
        Assert.Equal(9, reference.Length);
    }

    [Fact]
    public void Past_pickup_date_is_rejected()
    {
        var errors = BookingRules.Validate(Sample() with { PickupDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)) });
        Assert.Contains(errors, error => error.Contains("past"));
    }

    [Fact]
    public void Passenger_count_above_vehicle_maximum_is_rejected()
    {
        var errors = BookingRules.Validate(Sample() with { Adults = 5, PassengerMax = 4 });
        Assert.Contains(errors, error => error.Contains("passengers"));
    }

    [Fact]
    public void Valid_request_has_no_errors()
    {
        var errors = BookingRules.Validate(Sample());
        Assert.Empty(errors);
    }

    private static BookingCheck Sample() => new(
        "Jeddah",
        "King Abdulaziz Airport",
        "Makkah",
        "Hotel district",
        DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)),
        null,
        "Amina Khan",
        "amina@example.com",
        "+923001234567",
        2,
        0,
        0,
        2,
        4,
        null);
}
