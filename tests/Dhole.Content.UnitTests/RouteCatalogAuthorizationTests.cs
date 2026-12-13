using System.Security.Claims;
using Dhole.Content.Api.Authorization;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace Dhole.Content.UnitTests;

public sealed class RouteCatalogAuthorizationTests
{
    [Theory]
    [InlineData(true, true, true, "content", "dhole-route-discovery", "", true)]
    [InlineData(false, true, true, "content", "dhole-route-discovery", "", false)]
    [InlineData(true, false, true, "content", "dhole-route-discovery", "", false)]
    [InlineData(true, true, false, "content", "dhole-route-discovery", "", false)]
    [InlineData(true, true, true, "auth", "dhole-route-discovery", "", false)]
    [InlineData(true, true, true, "content", "other-service", "", false)]
    [InlineData(true, true, true, "content", "", "", false)]
    [InlineData(true, true, true, "content", "dhole-route-discovery", "session_id", false)]
    [InlineData(true, true, true, "content", "dhole-route-discovery", "sid", false)]
    [InlineData(true, true, true, "content", "dhole-route-discovery", "impersonation", false)]
    public void RequiresDedicatedMachineCapability(bool authenticated, bool machine, bool exactScope,
        string target, string source, string extraClaim, bool expected)
    {
        var claims = new List<Claim>
        {
            new("sub", machine ? "31b0f3f4-9187-4667-b85c-b871ce6399ab" : Guid.NewGuid().ToString()),
            new("scope", exactScope ? RouteCatalogAuthorization.Scope : "integrations.thirdparty.manage * dhole.content.internal.*"),
            new("integration_target", target),
            new("integration_source", source)
        };
        if (extraClaim.Length > 0) claims.Add(new(extraClaim, "true"));
        var http = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, authenticated ? "jwt" : null)) };
        Assert.Equal(expected, RouteCatalogAuthorization.Allows(http));
    }

    [Fact]
    public void AcceptsMappedSubjectButRejectsConflictingIdentityClaims()
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, "31b0f3f4-9187-4667-b85c-b871ce6399ab"),
            new("scp", RouteCatalogAuthorization.Scope),
            new("integration_target", "content"),
            new("integration_source", "dhole-route-discovery")
        };
        var identity = new ClaimsIdentity(claims, "jwt");
        var http = new DefaultHttpContext { User = new ClaimsPrincipal(identity) };
        Assert.True(RouteCatalogAuthorization.Allows(http));
        identity.AddClaim(new Claim("user_id", Guid.NewGuid().ToString()));
        Assert.False(RouteCatalogAuthorization.Allows(http));
    }
}
