using System.Diagnostics;
using QuantTrading.Host;
using Xunit;

namespace IntegrationTests;

public sealed class HostProcessTests
{
    [Fact]
    public async Task Host_StartsAsAProcessAndExitsSuccessfully()
    {
        var startInfo = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            WorkingDirectory = AppContext.BaseDirectory,
        };
        startInfo.ArgumentList.Add("exec");
        startInfo.ArgumentList.Add("--runtimeconfig");
        startInfo.ArgumentList.Add(Path.Combine(AppContext.BaseDirectory, "IntegrationTests.runtimeconfig.json"));
        startInfo.ArgumentList.Add(typeof(Bootstrap).Assembly.Location);

        using var process = new Process { StartInfo = startInfo };
        Assert.True(process.Start());
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(15));
        var standardOutput = process.StandardOutput.ReadToEndAsync(timeout.Token);
        var standardError = process.StandardError.ReadToEndAsync(timeout.Token);

        try
        {
            await process.WaitForExitAsync(timeout.Token);
        }
        finally
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
                // Reap the terminated child even when the test cancellation token is canceled.
                await process.WaitForExitAsync(CancellationToken.None);
            }
        }

        Assert.Equal(0, process.ExitCode);
        Assert.Equal(string.Empty, await standardError);
        Assert.Equal(
            $"Serengeti foundation ready. Trading is not implemented.{Environment.NewLine}",
            await standardOutput);
    }
}
