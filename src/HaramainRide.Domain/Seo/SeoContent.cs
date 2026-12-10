using HaramainRide.Domain.Common;

namespace HaramainRide.Domain.Seo;

public sealed class SeoEntryRecord : Entity
{
    public string PageUrl { get; set; } = "";
    public string LanguageCode { get; set; } = "en";
    public string PageTitle { get; set; } = "";
    public string MetaDescription { get; set; } = "";
    public string CanonicalUrl { get; set; } = "";
    public string RobotsDirective { get; set; } = "index, follow";
    public string H1 { get; set; } = "";
    public string OpenGraphTitle { get; set; } = "";
    public string OpenGraphDescription { get; set; } = "";
    public string OpenGraphImage { get; set; } = "";
    public string SchemaJson { get; set; } = "";
    public bool IncludeInSitemap { get; set; } = true;
    public bool IsPublished { get; set; }
}

public sealed class GuideArticle : Entity
{
    public string LanguageCode { get; set; } = "en";
    public string Slug { get; set; } = "";
    public string Title { get; set; } = "";
    public string Summary { get; set; } = "";
    public string Body { get; set; } = "";
    public bool IncludeInSitemap { get; set; }
    public bool IsPublished { get; set; }
}
