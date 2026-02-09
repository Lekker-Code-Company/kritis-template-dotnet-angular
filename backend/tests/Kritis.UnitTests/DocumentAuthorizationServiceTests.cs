using System.Security.Claims;
using FluentAssertions;
using Kritis.Application.Authorization;
using Kritis.Application.Documents;
using Kritis.Infrastructure.Authorization;
using Microsoft.Extensions.Options;

namespace Kritis.UnitTests;

public sealed class DocumentAuthorizationServiceTests
{
  [Fact]
  public async Task CanRead_Allows_Admin_Role()
  {
    var svc = CreateService(openFgaEnabled: false);
    var principal = Principal(sub: "user:alice", roles: [AppRoles.Admin]);
    var doc = DocumentDto.CreateNew("t", "b", ownerSubject: "user:bob");

    var allowed = await svc.CanReadAsync(principal, doc, CancellationToken.None);
    allowed.Should().BeTrue();
  }

  [Fact]
  public async Task CanRead_Allows_Owner()
  {
    var svc = CreateService(openFgaEnabled: false);
    var principal = Principal(sub: "user:alice", roles: []);
    var doc = DocumentDto.CreateNew("t", "b", ownerSubject: "user:alice");

    var allowed = await svc.CanReadAsync(principal, doc, CancellationToken.None);
    allowed.Should().BeTrue();
  }

  [Fact]
  public async Task CanRead_Denies_Without_Role_And_Without_Rebac()
  {
    var svc = CreateService(openFgaEnabled: false);
    var principal = Principal(sub: "user:alice", roles: []);
    var doc = DocumentDto.CreateNew("t", "b", ownerSubject: "user:bob");

    var allowed = await svc.CanReadAsync(principal, doc, CancellationToken.None);
    allowed.Should().BeFalse();
  }

  private static DocumentAuthorizationService CreateService(bool openFgaEnabled)
  {
    var openFga = new FakeOpenFgaClient();
    var options = Options.Create(new OpenFgaOptions { Enabled = openFgaEnabled, ApiUrl = "http://localhost:8080" });
    return new DocumentAuthorizationService(openFga, new OptionsMonitorStub<OpenFgaOptions>(options.Value));
  }

  private static ClaimsPrincipal Principal(string sub, string[] roles)
  {
    var claims = new List<Claim> { new("sub", sub), new(ClaimTypes.NameIdentifier, sub) };
    claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
    return new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
  }

  private sealed class FakeOpenFgaClient : IOpenFgaClient
  {
    public Task<bool> CheckAsync(string user, string relation, string @object, CancellationToken cancellationToken) =>
      Task.FromResult(false);
  }

  private sealed class OptionsMonitorStub<T> : IOptionsMonitor<T>
    where T : class
  {
    public OptionsMonitorStub(T currentValue) => CurrentValue = currentValue;
    public T CurrentValue { get; }
    public T Get(string? name) => CurrentValue;
    public IDisposable OnChange(Action<T, string?> listener) => new NoopDisposable();
    private sealed class NoopDisposable : IDisposable { public void Dispose() { } }
  }
}

