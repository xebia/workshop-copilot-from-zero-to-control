// A Copilot hook. The agent harness runs it before every tool call.
// It stops the agent from changing a test file that already exists.
using System.Text.Json;

// "deny" blocks the change. "ask" lets you decide for each change.
const string Decision = "deny";

// Only tools that write a file are checked. A shell command is not one of them.
string[] writeTools = ["edit", "create", "apply_patch", "str_replace_editor"];

try
{
    using var call = JsonDocument.Parse(Console.In.ReadToEnd());
    var tool = Text(call.RootElement, "toolName");
    var folder = Text(call.RootElement, "cwd");
    var arguments = Text(call.RootElement, "toolArgs").Replace("\\\\", "/");

    if (writeTools.Contains(tool))
    {
        // Is a test file that exists named in the arguments of the tool call?
        foreach (var file in Directory.EnumerateFiles(Path.Combine(folder, "tests"), "*.cs", SearchOption.AllDirectories))
        {
            var name = Path.GetRelativePath(folder, file).Replace('\\', '/');
            if (arguments.Contains(name, StringComparison.OrdinalIgnoreCase))
            {
                var reason = $"A hook protects existing tests. Do not change {name}. " +
                             "If you think the test is wrong, stop and explain why to the developer.";
                Console.Write($$"""{"permissionDecision":"{{Decision}}","permissionDecisionReason":"{{JsonEncodedText.Encode(reason)}}"}""");
                return;
            }
        }
    }
}
catch
{
    // Something unexpected in the input: no decision, the normal permission checks apply.
}

Console.Write("{}");

static string Text(JsonElement element, string name) =>
    !element.TryGetProperty(name, out var value) ? ""
    : value.ValueKind == JsonValueKind.String ? value.GetString() ?? ""
    : value.GetRawText();
