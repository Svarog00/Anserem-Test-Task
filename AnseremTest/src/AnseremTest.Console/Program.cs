using AnseremTest.Core;
using AnseremTest.Core.Models;

// Entry point of the console application.
// Usage:
//   AnseremTest.Console [path-to-config.json]
// The email To/Copy fields are read from standard input (two lines). When the
// process is run interactively, the user is prompted for each field.

try
{
    var configPath = args.Length > 0
        ? args[0]
        : Path.Combine(AppContext.BaseDirectory, "config.json");

    var config = ConfigLoader.Load(configPath);
    var service = new CopyFilterService(config);

    var (to, copy) = ReadEmailFields();

    var result = service.Apply(new Email { To = to, Copy = copy });

    Console.WriteLine($"To: {result.To}");
    Console.WriteLine($"Copy: {result.Copy}");
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    return 1;
}

static (string? To, string? Copy) ReadEmailFields()
{
    // When stdin is redirected (piped/scripted), read two plain lines without prompts.
    if (Console.IsInputRedirected)
    {
        var to = Console.ReadLine();
        var copy = Console.ReadLine();
        return (to, copy);
    }

    Console.Write("To: ");
    var toValue = Console.ReadLine();
    Console.Write("Copy: ");
    var copyValue = Console.ReadLine();
    return (toValue, copyValue);
}
