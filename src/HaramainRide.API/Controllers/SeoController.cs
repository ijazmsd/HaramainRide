using HaramainRide.Application.Seo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace HaramainRide.API.Controllers;

[ApiController]
[Route("api/seo")]
public sealed class SeoController : ControllerBase
{
    private readonly ISeoContentService _seo;

    public SeoController(ISeoContentService seo) => _seo = seo;

    [HttpGet]
    public async Task<ActionResult<SeoResponse>> Public([FromQuery] string pageUrl, [FromQuery] string languageCode, CancellationToken ct)
    {
        var row = await _seo.PublicAsync(pageUrl, languageCode, ct);
        return row is null ? NotFound() : Ok(row);
    }

    [HttpGet("guides")]
    public async Task<IActionResult> Guides([FromQuery] string lang, CancellationToken ct) =>
        Ok(await _seo.PublishedGuidesAsync(lang, ct));

    [HttpGet("guides/{slug}")]
    public async Task<ActionResult<GuideResponse>> Guide(string slug, [FromQuery] string lang, CancellationToken ct)
    {
        var row = await _seo.PublishedGuideAsync(lang, slug, ct);
        return row is null ? NotFound() : Ok(row);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("admin")]
    public async Task<IActionResult> Admin(CancellationToken ct) => Ok(await _seo.AdminListAsync(ct));

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Save(SeoWriteRequest request, CancellationToken ct) => Ok(await _seo.SaveAsync(request, ct));

    [Authorize(Roles = "Admin")]
    [HttpGet("audit")]
    public async Task<IActionResult> Audit(CancellationToken ct) => Ok(await _seo.AuditAsync(ct));

    [HttpGet("/sitemap.xml")]
    public async Task<IActionResult> Sitemap(CancellationToken ct)
    {
        var configured = HttpContext.RequestServices.GetRequiredService<IConfiguration>()["Website:PublicBaseUrl"];
        var site = string.IsNullOrWhiteSpace(configured) ? "https://DOMAIN_NAME" : configured;
        var xml = await _seo.SitemapXmlAsync(site, ct);
        return Content(xml, "application/xml");
    }
}
