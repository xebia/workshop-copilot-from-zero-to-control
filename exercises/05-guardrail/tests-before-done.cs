// A Copilot hook. The agent harness runs it when the agent wants to stop.
// It runs the unit tests. When they fail, the agent is sent back to work.
using System.Diagnostics;
using System.Text.Json;

try
{
    using var stop = JsonDocument.Parse(Console.In.ReadToEnd());
    var folder = stop.RootElement.GetProperty("cwd").GetString()!;

    // Send the agent back once. If the tests still fail after that, it is your turn.
    var sentBackAlready = stop.RootElement.TryGetProperty("stop_hook_active", out var active)
                          && active.ValueKind == JsonValueKind.True;

    if (!sentBackAlready)
    {
        var tests = Process.Start(new ProcessStartInfo("dotnet", "test tests/FlightDispatch.UnitTests --nologo")
        {
            WorkingDirectory = folder,
            RedirectStandardOutput = true,
        })!;
        var output = tests.StandardOutput.ReadToEnd();
        tests.WaitForExit();

        if (tests.ExitCode != 0)
        {
            // The lines that say what went wrong: a failed test or a build error.
            var failures = output.Split('\n')
                .Select(line => line.Trim())
                .Where(line => line.StartsWith("Failed") || line.Contains(": error "))
                .Distinct().Take(10);
            var reason = "You are not done: the unit tests fail.\n" + string.Join("\n", failures) +
                         "\nFind out why. Fix it, or stop and tell the developer what has to be decided.";
            Console.Write($$"""{"decision":"block","reason":"{{JsonEncodedText.Encode(reason)}}"}""");
            return;
        }
    }
}
catch
{
    // Something unexpected: no decision, the agent may stop.
}

Console.Write("{}");
