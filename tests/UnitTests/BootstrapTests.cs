using QuantTrading.Host;
using Xunit;

namespace UnitTests;

public sealed class BootstrapTests
{
    [Fact]
    public void Run_ReportsFoundationStatusAndReturnsSuccess()
    {
        using var output = new StringWriter();

        var exitCode = Bootstrap.Run(output);

        Assert.Equal(0, exitCode);
        Assert.Equal(
            $"Serengeti foundation ready. Trading is not implemented.{Environment.NewLine}",
            output.ToString());
    }
}
