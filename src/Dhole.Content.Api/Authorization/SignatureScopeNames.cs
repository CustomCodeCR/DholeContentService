namespace Dhole.Content.Api.Authorization;

public static class SignatureScopeNames
{
    public const string View = "dhole.content.signatures.view";
    public const string ViewDetail = "dhole.content.signatures.view-detail";
    public const string Subscribe = "dhole.content.signatures.subscribe";
    public const string Create = "dhole.content.signatures.create";
    public const string Edit = "dhole.content.signatures.edit";
    public const string Delete = "dhole.content.signatures.delete";

    public static IReadOnlyCollection<string> All => [View, ViewDetail, Subscribe, Create, Edit, Delete];
}
