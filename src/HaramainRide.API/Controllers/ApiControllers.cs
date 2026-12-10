using System.Security.Claims;
using HaramainRide.Application.Abstractions;
using HaramainRide.Application.Contracts;
using HaramainRide.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HaramainRide.API.Controllers;

[ApiController]
[Route("api/auth")]
[EnableRateLimiting("auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request, CancellationToken ct) =>
        Ok(await _auth.RegisterAsync(request, ct));

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken ct) =>
        Ok(await _auth.LoginAsync(request, ct));

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponse>> Refresh(RefreshRequest request, CancellationToken ct) =>
        Ok(await _auth.RefreshAsync(request.RefreshToken, ct));

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshRequest request, CancellationToken ct)
    {
        await _auth.LogoutAsync(request.RefreshToken, ct);
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<CustomerResponse>> Me(CancellationToken ct)
    {
        var profile = await _auth.MeAsync(UserId(), ct);
        return profile is null ? NotFound() : Ok(profile);
    }

    private string UserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub") ?? "";
}

[ApiController]
[Route("api/bookings")]
public sealed class BookingsController : ControllerBase
{
    private readonly IBookingService _bookings;

    public BookingsController(IBookingService bookings) => _bookings = bookings;

    [HttpPost]
    public async Task<ActionResult<BookingResponse>> Create(BookingRequest request, CancellationToken ct)
    {
        var userId = User.Identity?.IsAuthenticated == true ? User.FindFirstValue(ClaimTypes.NameIdentifier) : null;
        var created = await _bookings.CreateAsync(request, userId, ct);
        return Created($"/api/bookings/{created.Reference}", created);
    }

    [Authorize]
    [HttpGet("mine")]
    public async Task<IActionResult> Mine(CancellationToken ct) =>
        Ok(await _bookings.MineAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!, ct));

    [Authorize]
    [HttpGet("{reference}")]
    public async Task<ActionResult<BookingResponse>> Get(string reference, CancellationToken ct)
    {
        var isAdmin = User.IsInRole("Admin");
        var booking = await _bookings.GetByReferenceAsync(reference, User.FindFirstValue(ClaimTypes.NameIdentifier), isAdmin, ct);
        return booking is null ? NotFound() : Ok(booking);
    }

    [Authorize]
    [HttpPost("{reference}/cancellation")]
    public async Task<ActionResult<BookingResponse>> Cancel(string reference, CancellationRequest request, CancellationToken ct) =>
        Ok(await _bookings.RequestCancellationAsync(reference, User.FindFirstValue(ClaimTypes.NameIdentifier), request.Note, ct));

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> AdminList([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? status = null, [FromQuery] string? search = null, CancellationToken ct = default) =>
        Ok(await _bookings.AdminListAsync(page, pageSize, status, search, ct));

    [Authorize(Roles = "Admin")]
    [HttpPut("{reference}/status")]
    public async Task<ActionResult<BookingResponse>> Status(string reference, BookingStatusRequest request, CancellationToken ct) =>
        Ok(await _bookings.UpdateStatusAsync(reference, request, User.FindFirstValue(ClaimTypes.NameIdentifier)!, ct));
}

[ApiController]
[Route("api/vehicles")]
public sealed class VehiclesController : ControllerBase
{
    private readonly IVehicleService _vehicles;

    public VehiclesController(IVehicleService vehicles) => _vehicles = vehicles;

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct) => Ok(await _vehicles.ListPublicAsync(ct));

    [HttpGet("{slug}")]
    public async Task<ActionResult<VehicleResponse>> Get(string slug, CancellationToken ct)
    {
        var vehicle = await _vehicles.GetPublicAsync(slug, ct);
        return vehicle is null ? NotFound() : Ok(vehicle);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("admin/all")]
    public async Task<IActionResult> AdminAll(CancellationToken ct) => Ok(await _vehicles.ListAdminAsync(ct));

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<VehicleResponse>> Create(VehicleWriteRequest request, CancellationToken ct) =>
        Ok(await _vehicles.SaveAsync(null, request, ct));

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<VehicleResponse>> Update(Guid id, VehicleWriteRequest request, CancellationToken ct) =>
        Ok(await _vehicles.SaveAsync(id, request, ct));

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> Status(Guid id, [FromQuery] bool isActive, CancellationToken ct)
    {
        await _vehicles.SetActiveAsync(id, isActive, ct);
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _vehicles.DeleteAsync(id, ct);
        return NoContent();
    }
}

[ApiController]
[Route("api/catalog")]
public sealed class CatalogController : ControllerBase
{
    private readonly ICatalogService _catalog;

    public CatalogController(ICatalogService catalog) => _catalog = catalog;

    [HttpGet("cities")]
    public async Task<IActionResult> Cities(CancellationToken ct) => Ok(await _catalog.CitiesAsync(false, ct));

    [Authorize(Roles = "Admin")]
    [HttpGet("cities/all")]
    public async Task<IActionResult> AllCities(CancellationToken ct) => Ok(await _catalog.CitiesAsync(true, ct));

    [Authorize(Roles = "Admin")]
    [HttpPost("cities")]
    public async Task<IActionResult> SaveCity(CityWriteRequest request, CancellationToken ct) => Ok(await _catalog.SaveCityAsync(null, request, ct));

    [Authorize(Roles = "Admin")]
    [HttpPut("cities/{id:guid}")]
    public async Task<IActionResult> UpdateCity(Guid id, CityWriteRequest request, CancellationToken ct) => Ok(await _catalog.SaveCityAsync(id, request, ct));

    [HttpGet("routes")]
    public async Task<IActionResult> Routes(CancellationToken ct) => Ok(await _catalog.RoutesAsync(true, ct));

    [Authorize(Roles = "Admin")]
    [HttpPost("routes")]
    public async Task<IActionResult> SaveRoute(RouteWriteRequest request, CancellationToken ct) => Ok(await _catalog.SaveRouteAsync(null, request, ct));

    [Authorize(Roles = "Admin")]
    [HttpGet("prices")]
    public async Task<IActionResult> Prices(CancellationToken ct) => Ok(await _catalog.PricesAsync(ct));

    [Authorize(Roles = "Admin")]
    [HttpPost("prices")]
    public async Task<IActionResult> SavePrice(PriceWriteRequest request, CancellationToken ct) => Ok(await _catalog.SavePriceAsync(null, request, ct));
}

[ApiController]
[Route("api/partners")]
[Authorize(Roles = "Admin")]
public sealed class PartnersController : ControllerBase
{
    private readonly IPartnerService _partners;

    public PartnersController(IPartnerService partners) => _partners = partners;

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct) => Ok(await _partners.ListAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Create(PartnerWriteRequest request, CancellationToken ct) => Ok(await _partners.SaveAsync(null, request, ct));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, PartnerWriteRequest request, CancellationToken ct) => Ok(await _partners.SaveAsync(id, request, ct));

    [HttpGet("drivers")]
    public async Task<IActionResult> Drivers(CancellationToken ct) => Ok(await _partners.DriversAsync(ct));

    [HttpPost("drivers")]
    public async Task<IActionResult> SaveDriver(DriverWriteRequest request, CancellationToken ct) => Ok(await _partners.SaveDriverAsync(null, request, ct));

    [HttpPost("{id:guid}/documents")]
    [RequestSizeLimit(6_000_000)]
    public async Task<IActionResult> Upload(Guid id, IFormFile file, CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        var stored = await _partners.SaveDocumentAsync(id, file.FileName, file.ContentType, stream, ct);
        return Ok(new { stored });
    }
}

[ApiController]
[Route("api/settings")]
public sealed class SettingsController : ControllerBase
{
    private readonly ISettingsService _settings;

    public SettingsController(ISettingsService settings) => _settings = settings;

    [HttpGet("whatsapp")]
    public async Task<IActionResult> WhatsApp(CancellationToken ct) => Ok(await _settings.GetWhatsAppAsync(ct));

    [Authorize(Roles = "Admin")]
    [HttpPut("whatsapp")]
    public async Task<IActionResult> SaveWhatsApp(WhatsAppResponse request, CancellationToken ct) => Ok(await _settings.SaveWhatsAppAsync(request, ct));

    [HttpGet("website")]
    public async Task<IActionResult> Website(CancellationToken ct) => Ok(await _settings.GetWebsiteAsync(ct));

    [Authorize(Roles = "Admin")]
    [HttpPut("website")]
    public async Task<IActionResult> SaveWebsite(WebsiteResponse request, CancellationToken ct) => Ok(await _settings.SaveWebsiteAsync(request, ct));
}

[ApiController]
[Route("api/operations")]
[Authorize(Roles = "Admin")]
public sealed class OperationsController : ControllerBase
{
    private readonly IOperationsService _operations;

    public OperationsController(IOperationsService operations) => _operations = operations;

    [HttpGet("stats")]
    public async Task<IActionResult> Stats(CancellationToken ct) => Ok(await _operations.StatsAsync(ct));

    [HttpGet("customers")]
    public async Task<IActionResult> Customers(CancellationToken ct) => Ok(await _operations.CustomersAsync(ct));

    [HttpPost("payments")]
    public async Task<IActionResult> Payment(PaymentWriteRequest request, CancellationToken ct) =>
        Ok(await _operations.RecordPaymentAsync(request, User.FindFirstValue(ClaimTypes.NameIdentifier)!, ct));

    [HttpPost("payments/{id:guid}/confirm")]
    public async Task<IActionResult> ConfirmPayment(Guid id, [FromBody] ConfirmPaymentRequest request, CancellationToken ct) =>
        Ok(await _operations.MarkPaymentSucceededAsync(id, request.ProviderReference, User.FindFirstValue(ClaimTypes.NameIdentifier)!, ct));

    [HttpPost("refunds")]
    public async Task<IActionResult> Refund(RefundWriteRequest request, CancellationToken ct)
    {
        await _operations.RecordRefundAsync(request, User.FindFirstValue(ClaimTypes.NameIdentifier)!, ct);
        return NoContent();
    }

    [HttpPost("commissions")]
    public async Task<IActionResult> Commission(CommissionWriteRequest request, CancellationToken ct) =>
        Ok(await _operations.RecordCommissionAsync(request, ct));

    [HttpGet("audit")]
    public async Task<IActionResult> Audit([FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default) =>
        Ok(await _operations.AuditAsync(page, pageSize, ct));
}

public sealed record ConfirmPaymentRequest(string ProviderReference);
