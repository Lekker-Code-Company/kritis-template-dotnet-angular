using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Kritis.Application.Documents;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Kritis.IntegrationTests;

public sealed class ApiSmokeTests : IClassFixture<WebApplicationFactory<Program>>
{
  private readonly WebApplicationFactory<Program> _factory;

  public ApiSmokeTests(WebApplicationFactory<Program> factory)
  {
    _factory = factory;
  }

  [Fact]
  public async Task OpsHealth_Is_Anonymous()
  {
    using var client = _factory.CreateClient();
    var resp = await client.GetAsync("/ops/health");
    resp.StatusCode.Should().Be(HttpStatusCode.OK);
  }

  [Fact]
  public async Task Can_Create_And_Read_Document_With_Dev_Auth()
  {
    Environment.SetEnvironmentVariable("REQUIREMENT_ID", "REQ-1234");
    Environment.SetEnvironmentVariable("GIT_SHA", "deadbeef");
    Environment.SetEnvironmentVariable("BUILD_ID", "build-1");

    using var client = _factory.CreateClient();
    client.DefaultRequestHeaders.Add("X-Debug-Subject", "user:alice");
    client.DefaultRequestHeaders.Add("X-Debug-Roles", "kritis.writer");

    var create = new CreateDocumentRequest { Title = "Hello", Body = "World" };
    var createResp = await client.PostAsJsonAsync("/api/documents", create);
    createResp.StatusCode.Should().Be(HttpStatusCode.Created);

    var created = await createResp.Content.ReadFromJsonAsync<DocumentDto>();
    created.Should().NotBeNull();

    var getResp = await client.GetAsync($"/api/documents/{created!.Id:D}");
    getResp.StatusCode.Should().Be(HttpStatusCode.OK);

    var infoResp = await client.GetAsync("/ops/info");
    infoResp.StatusCode.Should().Be(HttpStatusCode.OK);
    var json = await infoResp.Content.ReadAsStringAsync();
    json.Should().Contain("REQ-1234");
    json.Should().Contain("deadbeef");
  }
}

