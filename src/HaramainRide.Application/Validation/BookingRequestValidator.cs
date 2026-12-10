using FluentValidation;
using HaramainRide.Application.Contracts;

namespace HaramainRide.Application.Validation;

public sealed class BookingRequestValidator : AbstractValidator<BookingRequest>
{
    public BookingRequestValidator()
    {
        RuleFor(x => x.PickupCity).NotEmpty();
        RuleFor(x => x.PickupLocation).NotEmpty();
        RuleFor(x => x.DropoffCity).NotEmpty();
        RuleFor(x => x.DropoffLocation).NotEmpty();
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Mobile).NotEmpty();
        RuleFor(x => x.Adults).GreaterThan(0);
        RuleFor(x => x.Children).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Infants).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Luggage).GreaterThanOrEqualTo(0);
    }
}
