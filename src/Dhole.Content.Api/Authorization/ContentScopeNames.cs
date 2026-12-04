namespace Dhole.Content.Api.Authorization;

// Retained solely for compiling retired CMS source. Not a registered permission catalog.
public static class ContentScopeNames
{
    public const string View = "cms.view";
    public const string Create = "cms.create";
    public const string Edit = "cms.edit";
    public const string Delete = "cms.delete";
    public const string Publish = "cms.publish";
    public const string MediaUpload = "cms.media.upload";
    public const string MediaDelete = "cms.media.delete";
    public const string PagesEdit = "cms.pages.edit";
    public const string NewsEdit = "cms.news.edit";
    public const string BannersEdit = "cms.banners.edit";
    public const string SeoEdit = "cms.seo.edit";
    public const string SettingsEdit = "cms.settings.edit";

    /// <summary>Complete scope contract exposed by the Content module.</summary>
    public static IReadOnlyCollection<string> All => SignatureScopeNames.All;
}
