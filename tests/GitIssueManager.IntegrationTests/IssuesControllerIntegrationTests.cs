using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentAssertions;
using GitIssueManager.Core.Application.DTOs;
using GitIssueManager.Core.Domain.Enums;
using Microsoft.AspNetCore.Mvc.Testing;
using NUnit.Framework;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace GitIssueManager.IntegrationTests;

[TestFixture]
public class IssuesControllerIntegrationTests
{
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;
    private WireMockServer _githubMockServer = null!;
    private WireMockServer _bitbucketMockServer = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _githubMockServer = WireMockServer.Start(9001);
        _bitbucketMockServer = WireMockServer.Start(9002);
     
        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Test");
                builder.ConfigureAppConfiguration((context, config) =>
                {
                    config.Sources.Clear();
                    config.AddInMemoryCollection(new Dictionary<string, string>
                    {
                        ["GitServices:GitHub:BaseUrl"] = "http://localhost:9001",
                        ["GitServices:GitHub:Token"] = "test-github-token",
                        ["GitServices:GitHub:UserAgent"] = "GitIssueManager-Test/1.0",
                        ["GitServices:GitHub:TimeoutSeconds"] = "30",
                        ["GitServices:Bitbucket:BaseUrl"] = "http://localhost:9002",
                        ["GitServices:Bitbucket:Token"] = "test-bitbucket-token",
                        ["GitServices:Bitbucket:UserAgent"] = "GitIssueManager-Test/1.0",
                        ["GitServices:Bitbucket:TimeoutSeconds"] = "30"
                    }!);
                });
            });

        _client = _factory.CreateClient();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _githubMockServer?.Stop();
        _bitbucketMockServer?.Stop();
        _client?.Dispose();
        _factory?.Dispose();
    }

    [SetUp]
    public void SetUp()
    {
        _githubMockServer.Reset();
        _bitbucketMockServer.Reset();
    }

    [Test]
    public async Task GetSupportedServices_ReturnsCorrectServices()
    {
        var response = await _client.GetAsync("/api/Issues/supported-services");
     
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var services = JsonSerializer.Deserialize<GitServiceType[]>(content, new JsonSerializerOptions 
        { 
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new JsonStringEnumConverter() }
        });

        services.Should().NotBeNull();
        services!.Should().HaveCount(2);
        services.Should().Contain(GitServiceType.GitHub);
        services.Should().Contain(GitServiceType.Bitbucket);
    }

    [Test]
    public async Task GetHealth_ReturnsHealthy()
    {
        var response = await _client.GetAsync("/health");
     
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Be("Healthy");
    }

    [Test]
    public async Task CreateIssue_GitHub_Success_ReturnsCreatedIssue()
    {
        var request = new CreateIssueRequest
        {
            Title = "Test issue GitHub",
            Description = "Test issue GitHub description"
        };

        var githubResponse = new
        {
            id = 1,
            number = 1,
            title = "Test issue GitHub",
            body = "Test issue GitHub description",
            state = "open",
            created_at = "2024-01-01T10:00:00Z",
            updated_at = "2024-01-01T10:00:00Z"
        };

        _githubMockServer
            .Given(Request.Create().WithPath("/repos/user/repo/issues").UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(201)
                .WithHeader("Content-Type", "application/json")
                .WithBody(JsonSerializer.Serialize(githubResponse)));

        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/api/Issues/GitHub/user/repo", content);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var issueResponse = JsonSerializer.Deserialize<IssueResponse>(responseContent, new JsonSerializerOptions 
        { 
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new JsonStringEnumConverter() }
        });

        issueResponse.Should().NotBeNull();
        issueResponse!.Id.Should().Be("1");
        issueResponse.Title.Should().Be("Test issue GitHub");
        issueResponse.Description.Should().Be("Test issue GitHub description");
        issueResponse.Status.Should().Be(IssueStatus.Open);
        issueResponse.GitService.Should().Be(GitServiceType.GitHub);
    }

    [Test]
    public async Task CreateIssue_Bitbucket_Success_ReturnsCreatedIssue()
    {
        var request = new CreateIssueRequest
        {
            Title = "Test issue Bitbucket",
            Description = "Test issue Bitbucket description"
        };

        var bitbucketResponse = new
        {
            id = 2,
            title = "Test issue Bitbucket",
            content = new { raw = "Test issue Bitbucket description" },
            state = "new",
            created_on = "2024-01-01T10:00:00Z",
            updated_on = "2024-01-01T10:00:00Z"
        };

        _bitbucketMockServer
            .Given(Request.Create().WithPath("/repositories/user/repo/issues").UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(201)
                .WithHeader("Content-Type", "application/json")
                .WithBody(JsonSerializer.Serialize(bitbucketResponse)));

        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/api/Issues/Bitbucket/user/repo", content);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var issueResponse = JsonSerializer.Deserialize<IssueResponse>(responseContent, new JsonSerializerOptions 
        { 
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new JsonStringEnumConverter() }
        });

        issueResponse.Should().NotBeNull();
        issueResponse!.Id.Should().Be("2");
        issueResponse.Title.Should().Be("Test issue Bitbucket");
        issueResponse.Description.Should().Be("Test issue Bitbucket description");
        issueResponse.Status.Should().Be(IssueStatus.Open);
        issueResponse.GitService.Should().Be(GitServiceType.Bitbucket);
    }

    [Test]
    public async Task GetIssue_GitHub_Success_ReturnsIssue()
    {
        var githubResponse = new
        {
            id = 1,
            number = 1,
            title = "Get issue GitHub",
            body = "Get issue GitHub description",
            state = "open",
            created_at = "2024-01-01T10:00:00Z",
            updated_at = "2024-01-01T11:00:00Z"
        };

        _githubMockServer
            .Given(Request.Create().WithPath("/repos/user/repo/issues/1").UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(200)
                .WithHeader("Content-Type", "application/json")
                .WithBody(JsonSerializer.Serialize(githubResponse)));

        var response = await _client.GetAsync("/api/Issues/GitHub/user/repo/1");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var issueResponse = JsonSerializer.Deserialize<IssueResponse>(responseContent, new JsonSerializerOptions 
        { 
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new JsonStringEnumConverter() }
        });

        issueResponse.Should().NotBeNull();
        issueResponse!.Id.Should().Be("1");
        issueResponse.Title.Should().Be("Get issue GitHub");
    }

    [Test]
    public async Task UpdateIssue_GitHub_Success_ReturnsUpdatedIssue()
    {
        var request = new UpdateIssueRequest
        {
            Title = "Update issue GitHub",
            Description = "Update issue GitHub description"
        };

        var githubResponse = new
        {
            id = 1,
            number = 1,
            title = "Update issue GitHub",
            body = "Update issue GitHub description",
            state = "open",
            created_at = "2024-01-01T10:00:00Z",
            updated_at = "2024-01-01T12:00:00Z"
        };

        _githubMockServer
            .Given(Request.Create().WithPath("/repos/user/repo/issues/1").UsingPatch())
            .RespondWith(Response.Create()
                .WithStatusCode(200)
                .WithHeader("Content-Type", "application/json")
                .WithBody(JsonSerializer.Serialize(githubResponse)));

        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _client.PutAsync("/api/Issues/GitHub/user/repo/1", content);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var issueResponse = JsonSerializer.Deserialize<IssueResponse>(responseContent, new JsonSerializerOptions 
        { 
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new JsonStringEnumConverter() }
        });

        issueResponse.Should().NotBeNull();
        issueResponse!.Title.Should().Be("Update issue GitHub");
        issueResponse.Description.Should().Be("Update issue GitHub description");
    }

    [Test]
    public async Task CloseIssue_GitHub_Success_ReturnsClosedIssue()
    {
        var githubResponse = new
        {
            id = 1,
            number = 1,
            title = "Close issue GitHub",
            body = "Close issue GitHub description",
            state = "closed",
            created_at = "2024-01-01T10:00:00Z",
            updated_at = "2024-01-01T13:00:00Z"
        };

        _githubMockServer
            .Given(Request.Create().WithPath("/repos/user/repo/issues/1").UsingPatch())
            .RespondWith(Response.Create()
                .WithStatusCode(200)
                .WithHeader("Content-Type", "application/json")
                .WithBody(JsonSerializer.Serialize(githubResponse)));

        var response = await _client.PatchAsync("/api/Issues/GitHub/user/repo/1/close", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var issueResponse = JsonSerializer.Deserialize<IssueResponse>(responseContent, new JsonSerializerOptions 
        { 
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new JsonStringEnumConverter() }
        });

        issueResponse.Should().NotBeNull();
        issueResponse!.Status.Should().Be(IssueStatus.Closed);
    }

    [Test]
    public async Task CreateIssue_InvalidRepository_ReturnsBadRequest()
    {
        var request = new CreateIssueRequest
        {
            Title = "Invalid repo test",
            Description = "Invalid repo test description"
        };

        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/api/Issues/GitHub/invalid-repo-format", content);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task CreateIssue_GitHub_NotFound_ReturnsNotFound()
    {
        var request = new CreateIssueRequest
        {
            Title = "Invalid repo test",
            Description = "Invalid repo test description"
        };

        _githubMockServer
            .Given(Request.Create().WithPath("/repos/fake/repo/issues").UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(404)
                .WithHeader("Content-Type", "application/json")
                .WithBody("{\"message\": \"Not Found\"}"));

        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/api/Issues/GitHub/fake/repo", content);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
