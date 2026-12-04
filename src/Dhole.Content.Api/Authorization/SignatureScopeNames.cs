namespace Dhole.Content.Api.Authorization;

public static class SignatureScopeNames
{
    public const string View = "content.signatures.view";
    public const string Create = "content.signatures.create";
    public const string Edit = "content.signatures.edit";
    public const string Delete = "content.signatures.delete";

    public static IReadOnlyCollection<string> All => [View, Create, Edit, Delete];
}
