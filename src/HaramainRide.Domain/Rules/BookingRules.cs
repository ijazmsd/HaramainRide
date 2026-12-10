using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace HaramainRide.Domain.Rules;

public static class BookingReference
{
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public static string Create()
    {
        Span<char> chars = stackalloc char[6];
        Span<byte> bytes = stackalloc byte[6];
        RandomNumberGenerator.Fill(bytes);
        for (var i = 0; i < chars.Length; i++)
        {
            chars[i] = Alphabet[bytes[i] % Alphabet.Length];
        }

        return "HR-" + new string(chars);
    }
}

public static partial class BookingRules
{
    public static IReadOnlyList<string> Validate(BookingCheck input)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(input.PickupCity)) errors.Add("Pickup city is required.");
        if (string.IsNullOrWhiteSpace(input.PickupLocation)) errors.Add("Pickup location is required.");
        if (string.IsNullOrWhiteSpace(input.DropoffCity)) errors.Add("Drop-off city is required.");
        if (string.IsNullOrWhiteSpace(input.DropoffLocation)) errors.Add("Drop-off location is required.");
        if (input.PickupDate < DateOnly.FromDateTime(DateTime.UtcNow)) errors.Add("Pickup date cannot be in the past.");
        if (input.ReturnDate is not null && input.ReturnDate < input.PickupDate) errors.Add("Return date must be on or after the pickup date.");
        if (string.IsNullOrWhiteSpace(input.FullName)) errors.Add("Full name is required.");
        if (string.IsNullOrWhiteSpace(input.Email) || !EmailRegex().IsMatch(input.Email.Trim())) errors.Add("A valid email is required.");
        var digits = new string((input.Mobile ?? "").Where(char.IsDigit).ToArray());
        if (digits.Length is < 6 or > 15) errors.Add("A valid mobile number is required.");
        if (input.Adults < 1) errors.Add("At least one adult is required.");
        var seats = input.Adults + input.Children + input.Infants;
        if (input.PassengerMax is int max && seats > max) errors.Add($"This vehicle is configured for at most {max} passengers.");
        if (input.LuggageMax is int luggageMax && input.Luggage > luggageMax) errors.Add($"This vehicle is configured for at most {luggageMax} pieces of luggage.");
        if (input.Luggage < 0) errors.Add("Luggage cannot be negative.");
        return errors;
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.CultureInvariant)]
    private static partial Regex EmailRegex();
}

public sealed record BookingCheck(
    string PickupCity,
    string PickupLocation,
    string DropoffCity,
    string DropoffLocation,
    DateOnly PickupDate,
    DateOnly? ReturnDate,
    string FullName,
    string Email,
    string Mobile,
    int Adults,
    int Children,
    int Infants,
    int Luggage,
    int? PassengerMax,
    int? LuggageMax);
