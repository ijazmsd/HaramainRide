namespace HaramainRide.Application.Seo;

public sealed record SeoWriteRequest(
    string PageUrl,
    string LanguageCode,
    string PageTitle,
    string MetaDescription,
    string CanonicalUrl,
    string RobotsDirective,
    string H1,
    string OpenGraphTitle,
    string OpenGraphDescription,
    string OpenGraphImage,
    string SchemaJson,
    bool IncludeInSitemap,
    bool IsPublished);

public sealed record SeoResponse(
    Guid Id,
    string PageUrl,
    string LanguageCode,
    string PageTitle,
    string MetaDescription,
    string CanonicalUrl,
    string RobotsDirective,
    string H1,
    string OpenGraphTitle,
    string OpenGraphDescription,
    string OpenGraphImage,
    string SchemaJson,
    bool IncludeInSitemap,
    bool IsPublished);

public sealed record GuideResponse(string Slug, string Title, string Summary, string Body, string LanguageCode);
public sealed record SeoAuditItem(string PageUrl, string LanguageCode, IReadOnlyList<string> Problems);

public interface ISeoContentService
{
    Task<SeoResponse?> PublicAsync(string pageUrl, string languageCode, CancellationToken ct);
    Task<IReadOnlyList<SeoResponse>> AdminListAsync(CancellationToken ct);
    Task<SeoResponse> SaveAsync(SeoWriteRequest request, CancellationToken ct);
    Task<IReadOnlyList<GuideResponse>> PublishedGuidesAsync(string languageCode, CancellationToken ct);
    Task<GuideResponse?> PublishedGuideAsync(string languageCode, string slug, CancellationToken ct);
    Task<IReadOnlyList<SeoAuditItem>> AuditAsync(CancellationToken ct);
    Task<string> SitemapXmlAsync(string siteUrl, CancellationToken ct);
}
