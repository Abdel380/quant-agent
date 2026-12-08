using TradingEngine;
using Xunit;

namespace TradingEngine.Tests;

public sealed class StartupTests
{
    [Fact]
    public void Main_CompletesSuccessfully()
    {
        var exitCode = Program.Main();

        Assert.Equal(0, exitCode);
    }
}
