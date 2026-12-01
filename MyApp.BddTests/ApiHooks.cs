using Reqnroll;

namespace MyApp.BddTests;

[Binding]
public class ApiHooks
{
    private readonly ApiContext _context;

    public ApiHooks(ApiContext context)
    {
        _context = context;
    }

    [AfterScenario]
    [Scope(Tag = "api")]
    public void CleanUp()
    {
        _context.Response?.Dispose();
        _context.Client.Dispose();
        _context.Factory.Dispose();
    }
}