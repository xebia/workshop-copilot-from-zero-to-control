using System.Diagnostics;
using System.Text;
using NUnit.Framework;

namespace FlightDispatch.PlaywrightTests;

// Starts the web application once for the whole test run on a fixed port, backed by an isolated SQLite file.
[SetUpFixture]
public class WebAppFixture
{
    public const string BaseUrl = "http://127.0.0.1:5178";

#if DEBUG
    private const string BuildConfiguration = "Debug";
#else
    private const string BuildConfiguration = "Release";
#endif

    public static string DatabasePath { get; private set; } = string.Empty;

    private Process? _process;
    private readonly StringBuilder _appOutput = new();

    [OneTimeSetUp]
    public async Task StartAppAsync()
    {
        var webProjectPath = LocateWebProject();
        DatabasePath = Path.Combine(Path.GetTempPath(), $"flightdispatch-pw-{Guid.NewGuid():N}.db");

        // The test project build already compiled the web project, so skip a second build.
        var startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = $"run --project \"{webProjectPath}\" --configuration {BuildConfiguration} --no-build --no-launch-profile --urls {BaseUrl}",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        startInfo.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";
        startInfo.Environment["ConnectionStrings__FlightDispatch"] = $"Data Source={DatabasePath}";

        _process = Process.Start(startInfo)
            ?? throw new InvalidOperationException("Failed to start the web application.");

        // Drain the app's output so a full pipe buffer can never block it.
        _process.OutputDataReceived += (_, e) => CaptureOutput(e.Data);
        _process.ErrorDataReceived += (_, e) => CaptureOutput(e.Data);
        _process.BeginOutputReadLine();
        _process.BeginErrorReadLine();

        await WaitForReadyAsync(BaseUrl);
    }

    [OneTimeTearDown]
    public void StopApp()
    {
        if (_process is { HasExited: false })
        {
            _process.Kill(entireProcessTree: true);
            _process.WaitForExit(10_000);
        }

        _process?.Dispose();

        foreach (var suffix in new[] { string.Empty, "-shm", "-wal" })
        {
            var path = DatabasePath + suffix;
            if (File.Exists(path))
            {
                try
                {
                    File.Delete(path);
                }
                catch (IOException)
                {
                }
            }
        }
    }

    private void CaptureOutput(string? line)
    {
        if (line is null)
        {
            return;
        }

        lock (_appOutput)
        {
            if (_appOutput.Length < 20_000)
            {
                _appOutput.AppendLine(line);
            }
        }
    }

    private async Task WaitForReadyAsync(string baseUrl)
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        var deadline = DateTime.UtcNow.AddSeconds(60);

        while (DateTime.UtcNow < deadline)
        {
            if (_process is { HasExited: true })
            {
                break;
            }

            try
            {
                var response = await client.GetAsync($"{baseUrl}/Flights");
                if (response.IsSuccessStatusCode)
                {
                    return;
                }
            }
            catch (HttpRequestException)
            {
            }
            catch (TaskCanceledException)
            {
            }

            await Task.Delay(500);
        }

        string output;
        lock (_appOutput)
        {
            output = _appOutput.ToString();
        }

        throw new TimeoutException(
            $"The web application did not become ready at {baseUrl}. Is another copy of the app or a previous test run still using the port? App output:{Environment.NewLine}{output}");
    }

    private static string LocateWebProject()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, "src", "FlightDispatch.Web", "FlightDispatch.Web.csproj");
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException("Could not locate FlightDispatch.Web.csproj by walking up from the test output directory.");
    }
}
