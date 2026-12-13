using Dhole.Content.Api.Authorization;
using Xunit;

namespace Dhole.Content.UnitTests;

public sealed class SignaturePermissionContractTests
{
    [Fact]
    public void ActiveContractContainsOnlySignaturePermissions()
    {
        var expected = new[] { "dhole.content.signatures.view", "dhole.content.signatures.view-detail",
            "dhole.content.signatures.subscribe", "dhole.content.signatures.create", "dhole.content.signatures.edit", "dhole.content.signatures.delete" };
        Assert.Equal(expected.Order(), SignatureScopeNames.All.Order());
        Assert.Equal(expected.Order(), ContentScopeNames.All.Order());
        Assert.DoesNotContain(SignatureScopeNames.All, scope => scope.StartsWith("cms.", StringComparison.Ordinal) || scope.StartsWith("content.signatures.", StringComparison.Ordinal));
    }
}
