using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using HaramainRide.Application.Common;
using HaramainRide.Application.Seo;
using HaramainRide.Domain.Seo;
using HaramainRide.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HaramainRide.Infrastructure.Services;

public sealed partial class SeoContentService : ISeoContentService
{
    private readonly AppDbContext _db;

    public SeoContentService(AppDbContext db) => _db = db;

    public async Task<SeoResponse?> PublicAsync(string pageUrl, string languageCode, CancellationToken ct)
    {
        var row = await _db.SeoEntries.FirstOrDefaultAsync(x => x.PageUrl == pageUrl && x.LanguageCode == languageCode && x.IsPublished, ct);
        return row is null ? null : Map(row);
    }

    public async Task<IReadOnlyList<SeoResponse>> AdminListAsync(CancellationToken ct) =>
        (await _db.SeoEntries.OrderBy(x => x.PageUrl).ToListAsync(ct)).Select(Map).ToList();

    public async Task<SeoResponse> SaveAsync(SeoWriteRequest request, CancellationToken ct)
    {
        var pageUrl = Clean(request.PageUrl, 300);
        var language = Clean(request.LanguageCode, 8).ToLowerInvariant();
        if (!pageUrl.StartsWith('/')) throw new AppException("Page URL must start with /.");
        if (language is not ("en" or "ar" or "ur" or "id" or "de" or "fr")) throw new AppException("Language must be en, ar, ur, id, de, or fr.");
        var schema = CleanSchema(request.SchemaJson);
        var row = await _db.SeoEntries.FirstOrDefaultAsync(x => x.PageUrl == pageUrl && x.LanguageCode == language, ct);
        if (row is null)
        {
            row = new SeoEntryRecord { PageUrl = pageUrl, LanguageCode = language };
            _db.SeoEntries.Add(row);
        }
        row.PageTitle = Clean(request.PageTitle, 180);
        row.MetaDescription = Clean(request.MetaDescription, 320);
        row.CanonicalUrl = Clean(request.CanonicalUrl, 300);
        row.RobotsDirective = Clean(request.RobotsDirective, 40);
        row.H1 = Clean(request.H1, 180);
        row.OpenGraphTitle = Clean(request.OpenGraphTitle, 180);
        row.OpenGraphDescription = Clean(request.OpenGraphDescription, 320);
        row.OpenGraphImage = Clean(request.OpenGraphImage, 300);
        row.SchemaJson = schema;
        row.IncludeInSitemap = request.IncludeInSitemap;
        row.IsPublished = request.IsPublished;
        row.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return Map(row);
    }

    public async Task<IReadOnlyList<GuideResponse>> PublishedGuidesAsync(string languageCode, CancellationToken ct) =>
        await _db.GuideArticles.Where(x => x.IsPublished && x.LanguageCode == languageCode)
            .OrderByDescending(x => x.UpdatedAt)
            .Select(x => new GuideResponse(x.Slug, x.Title, x.Summary, "", x.LanguageCode))
            .ToListAsync(ct);

    public async Task<GuideResponse?> PublishedGuideAsync(string languageCode, string slug, CancellationToken ct)
    {
        var row = await _db.GuideArticles.FirstOrDefaultAsync(x => x.IsPublished && x.LanguageCode == languageCode && x.Slug == slug, ct);
        return row is null ? null : new GuideResponse(row.Slug, row.Title, row.Summary, row.Body, row.LanguageCode);
    }

    public async Task<IReadOnlyList<SeoAuditItem>> AuditAsync(CancellationToken ct)
    {
        var rows = await _db.SeoEntries.ToListAsync(ct);
        return rows.Select(row =>
        {
            var problems = new List<string>();
            if (string.IsNullOrWhiteSpace(row.PageTitle)) problems.Add("missing title");
            if (string.IsNullOrWhiteSpace(row.MetaDescription)) problems.Add("missing description");
            if (string.IsNullOrWhiteSpace(row.H1)) problems.Add("missing h1");
            return new SeoAuditItem(row.PageUrl, row.LanguageCode, problems);
        }).Where(x => x.Problems.Count > 0).ToList();
    }

    public async Task<string> SitemapXmlAsync(string siteUrl, CancellationToken ct)
    {
        var root = siteUrl.TrimEnd('/');
        var paths = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var path in BuiltInPaths) paths.Add(path);
        var stored = await _db.SeoEntries.Where(x => x.IsPublished && x.IncludeInSitemap && !x.RobotsDirective.Contains("noindex")).ToListAsync(ct);
        foreach (var row in stored) paths.Add(row.PageUrl);
        var guides = await _db.GuideArticles.Where(x => x.IsPublished && x.IncludeInSitemap).ToListAsync(ct);
        foreach (var guide in guides) paths.Add($"/{guide.LanguageCode}/guides/{guide.Slug}");
        var xml = new StringBuilder();
        xml.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
        xml.Append("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\" xmlns:xhtml=\"http://www.w3.org/1999/xhtml\">");
        foreach (var path in paths)
        {
            xml.Append("<url><loc>").Append(root).Append(System.Net.WebUtility.HtmlEncode(path)).Append("</loc></url>");
        }
        xml.Append("</urlset>");
        return xml.ToString();
    }

    private static SeoResponse Map(SeoEntryRecord row) => new(
        row.Id, row.PageUrl, row.LanguageCode, row.PageTitle, row.MetaDescription, row.CanonicalUrl, row.RobotsDirective,
        row.H1, row.OpenGraphTitle, row.OpenGraphDescription, row.OpenGraphImage, row.SchemaJson, row.IncludeInSitemap, row.IsPublished);

    private static string Clean(string? value, int max)
    {
        var text = value ?? "";
        text = TagRegex().Replace(text, "");
        if (text.Contains("javascript:", StringComparison.OrdinalIgnoreCase)) throw new AppException("Metadata cannot contain scripts.");
        text = text.Trim();
        return text.Length > max ? text[..max] : text;
    }

    private static string CleanSchema(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "";
        try { JsonDocument.Parse(value); }
        catch { throw new AppException("Schema JSON is not valid."); }
        if (value.Contains("<script", StringComparison.OrdinalIgnoreCase) || value.Contains("javascript:", StringComparison.OrdinalIgnoreCase))
        {
            throw new AppException("Schema cannot contain scripts.");
        }
        return value.Length > 8000 ? throw new AppException("Schema JSON is too long.") : value;
    }

    [GeneratedRegex("<[^>]+>", RegexOptions.CultureInvariant)]
    private static partial Regex TagRegex();

    private static readonly string[] BuiltInPaths =
    [
        "/en", "/ar", "/ur", "/id",
        "/en/umrah-transportation-saudi-arabia", "/ar/نقل-المعتمرين", "/ur/umrah-transport-saudi-arabia", "/id/transportasi-umrah-arab-saudi",
        "/en/jeddah-airport-to-makkah", "/id/transportasi-bandara-jeddah-ke-makkah", "/ar/النقل-من-مطار-جدة-إلى-مكة", "/ur/jeddah-airport-to-makkah",
        "/en/makkah-to-madinah-taxi", "/id/taksi-makkah-ke-madinah", "/ur/makkah-to-madinah",
        "/en/umrah-transport-from-pakistan", "/id/transportasi-umrah-dari-indonesia",
        "/en/saudi-transport-for-uk-travellers", "/en/saudi-transport-for-malaysian-travellers", "/en/saudi-transport-for-bangladeshi-travellers",
        "/en/vehicles", "/en/vehicles/hyundai-staria", "/en/vehicles/hyundai-h1", "/en/vehicles/toyota-hiace", "/en/vehicles/toyota-camry"
    ];
}
