using HaramainRide.Application.Common;
using HaramainRide.Application.Contracts;

namespace HaramainRide.Application.Abstractions;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct);
    Task<AuthResponse> RefreshAsync(string refreshToken, CancellationToken ct);
    Task LogoutAsync(string refreshToken, CancellationToken ct);
    Task<CustomerResponse?> MeAsync(string userId, CancellationToken ct);
}

public interface ICurrentUser
{
    string? UserId { get; }
    bool IsAdmin { get; }
}

public interface IBookingService
{
    Task<BookingResponse> CreateAsync(BookingRequest request, string? userId, CancellationToken ct);
    Task<BookingResponse?> GetByReferenceAsync(string reference, string? userId, bool isAdmin, CancellationToken ct);
    Task<IReadOnlyList<BookingResponse>> MineAsync(string userId, CancellationToken ct);
    Task<PagedResult<BookingResponse>> AdminListAsync(int page, int pageSize, string? status, string? search, CancellationToken ct);
    Task<BookingResponse> UpdateStatusAsync(string reference, BookingStatusRequest request, string adminUserId, CancellationToken ct);
    Task<BookingResponse> RequestCancellationAsync(string reference, string? userId, string note, CancellationToken ct);
}

public interface IVehicleService
{
    Task<IReadOnlyList<VehicleResponse>> ListPublicAsync(CancellationToken ct);
    Task<VehicleResponse?> GetPublicAsync(string slug, CancellationToken ct);
    Task<IReadOnlyList<VehicleResponse>> ListAdminAsync(CancellationToken ct);
    Task<VehicleResponse> SaveAsync(Guid? id, VehicleWriteRequest request, CancellationToken ct);
    Task SetActiveAsync(Guid id, bool isActive, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}

public interface ICatalogService
{
    Task<IReadOnlyList<CityResponse>> CitiesAsync(bool includeInactive, CancellationToken ct);
    Task<CityResponse> SaveCityAsync(Guid? id, CityWriteRequest request, CancellationToken ct);
    Task<IReadOnlyList<RouteResponse>> RoutesAsync(bool publicOnly, CancellationToken ct);
    Task<RouteResponse> SaveRouteAsync(Guid? id, RouteWriteRequest request, CancellationToken ct);
    Task<IReadOnlyList<PriceResponse>> PricesAsync(CancellationToken ct);
    Task<PriceResponse> SavePriceAsync(Guid? id, PriceWriteRequest request, CancellationToken ct);
}

public interface IPartnerService
{
    Task<IReadOnlyList<PartnerResponse>> ListAsync(CancellationToken ct);
    Task<PartnerResponse> SaveAsync(Guid? id, PartnerWriteRequest request, CancellationToken ct);
    Task<IReadOnlyList<DriverResponse>> DriversAsync(CancellationToken ct);
    Task<DriverResponse> SaveDriverAsync(Guid? id, DriverWriteRequest request, CancellationToken ct);
    Task<string> SaveDocumentAsync(Guid partnerId, string fileName, string contentType, Stream content, CancellationToken ct);
}

public interface ISettingsService
{
    Task<WhatsAppResponse> GetWhatsAppAsync(CancellationToken ct);
    Task<WhatsAppResponse> SaveWhatsAppAsync(WhatsAppResponse request, CancellationToken ct);
    Task<WebsiteResponse> GetWebsiteAsync(CancellationToken ct);
    Task<WebsiteResponse> SaveWebsiteAsync(WebsiteResponse request, CancellationToken ct);
}

public interface IOperationsService
{
    Task<DashboardStats> StatsAsync(CancellationToken ct);
    Task<IReadOnlyList<CustomerResponse>> CustomersAsync(CancellationToken ct);
    Task<PaymentResponse> RecordPaymentAsync(PaymentWriteRequest request, string adminUserId, CancellationToken ct);
    Task<PaymentResponse> MarkPaymentSucceededAsync(Guid paymentId, string providerReference, string adminUserId, CancellationToken ct);
    Task RecordRefundAsync(RefundWriteRequest request, string adminUserId, CancellationToken ct);
    Task<CommissionResponse> RecordCommissionAsync(CommissionWriteRequest request, CancellationToken ct);
    Task<PagedResult<AuditResponse>> AuditAsync(int page, int pageSize, CancellationToken ct);
}

public interface IAuditWriter
{
    Task WriteAsync(string? userId, string action, string entityName, string entityId, string detail, CancellationToken ct);
}
