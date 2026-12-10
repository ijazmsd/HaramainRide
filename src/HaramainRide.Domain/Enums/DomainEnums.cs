namespace HaramainRide.Domain.Enums;

public enum BookingStatus
{
    Pending = 0,
    UnderReview = 1,
    AwaitingPartnerConfirmation = 2,
    AwaitingCustomerApproval = 3,
    AwaitingPayment = 4,
    Confirmed = 5,
    DriverAssigned = 6,
    InProgress = 7,
    Completed = 8,
    Cancelled = 9,
    Refunded = 10
}

public enum JourneyType
{
    OneWay = 0,
    Return = 1
}

public enum PickupType
{
    Airport = 0,
    Hotel = 1,
    Other = 2
}

public enum PartnerStatus
{
    PendingVerification = 0,
    UnderReview = 1,
    Verified = 2,
    Rejected = 3,
    Suspended = 4
}

public enum PaymentStatus
{
    Pending = 0,
    RequiresAction = 1,
    Succeeded = 2,
    Failed = 3,
    Cancelled = 4
}
