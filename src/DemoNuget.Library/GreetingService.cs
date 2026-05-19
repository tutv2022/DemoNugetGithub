namespace DemoNuget.Library;

public static class GreetingService
{
    public static string Greet(string name) =>
        string.IsNullOrWhiteSpace(name)
            ? "Hello from DemoNuget.Library!"
            : $"Hello, {name}! (from DemoNuget.Library)";
}
