using Microsoft.AspNetCore.Mvc.Testing;

namespace MyApp.BddTests;

public class ApiContext
{
    public WebApplicationFactory<Program> Factory { get; }
    public HttpClient Client { get; }
    public HttpResponseMessage? Response { get; set; }

    public ApiContext()
    {
        Factory = new WebApplicationFactory<Program>();
        Client = Factory.CreateClient();
    }
}