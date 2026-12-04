using Dhole.Content.Api.Authorization;
using Xunit;

namespace Dhole.Content.UnitTests;

public sealed class SignaturePermissionContractTests
{
    [Fact]
    public void ActiveContractContainsOnlySignaturePermissions()
    {
        var expected = new[] { "content.signatures.view", "content.signatures.create", "content.signatures.edit", "content.signatures.delete" };
        Assert.Equal(expected.Order(), SignatureScopeNames.All.Order());
        Assert.Equal(expected.Order(), ContentScopeNames.All.Order());
        Assert.DoesNotContain(SignatureScopeNames.All, scope => scope.StartsWith("cms.", StringComparison.Ordinal));
    }
}
