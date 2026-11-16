using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PaikariFlow.Api;
using Xunit;

public sealed class StatusTests
{
    [Theory]
    [InlineData(true, HttpStatusCode.OK, "ready")]
    [InlineData(false, HttpStatusCode.ServiceUnavailable, "degraded")]
    public async Task Status_reports_dependency_state(bool ready, HttpStatusCode expectedCode, string expectedStatus)
    {
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IDatabaseProbe>();
                services.AddSingleton<IDatabaseProbe>(new StubProbe(ready));
            }));
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/api/v1/status");
        Assert.Equal(expectedCode, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<StatusResponse>();
        Assert.Equal(expectedStatus, body!.Status);
        Assert.Equal("PaikariFlow", body.Application);
    }
    [Fact]
    public async Task Liveness_does_not_require_a_database()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/live")).StatusCode);
    }
    private sealed class StubProbe(bool ready) : IDatabaseProbe
    {
        public Task<DatabaseState> CheckAsync(CancellationToken cancellationToken) =>
            Task.FromResult(new DatabaseState(ready, ready ? "connected" : "unavailable", ready ? "current" : "unknown"));
    }
}
