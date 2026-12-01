using System.Net;
using ClinicSpace.Tests.TestHelpers;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ClinicSpace.Tests.Integration;

public class AuthorisationTests : IClassFixture<TestWebAppFactory>
{
    private readonly TestWebAppFactory _factory;

    public AuthorisationTests(TestWebAppFactory factory) => _factory = factory;

    private HttpClient CreateClient(string? userHeader = null)
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        if (userHeader is not null)
            client.DefaultRequestHeaders.Add(TestAuthHandler.HeaderName, userHeader);
        return client;
    }

    private static string Requester => $"{TestData.RequesterId}|Requester";

    [Fact]
    public async Task AnonymousUser_IsRedirectedToLogin()
    {
        var response = await CreateClient().GetAsync("/Requests");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/Login", response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task Requester_CannotOpenAdminPages()
    {
        var response = await CreateClient(Requester).GetAsync("/AdminRequests");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/AccessDenied", response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task Requester_GetsNotFound_ForAnotherUsersRequest()
    {
        var response = await CreateClient(Requester)
            .GetAsync($"/Requests/Details/{TestWebAppFactory.OtherUsersRequestId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task SignedInUser_CanLoadRegionsFromTheApi()
    {
        var response = await CreateClient(Requester).GetAsync("/api/regions");

        response.EnsureSuccessStatusCode();
        Assert.Contains("Staffordshire", await response.Content.ReadAsStringAsync());
    }
}