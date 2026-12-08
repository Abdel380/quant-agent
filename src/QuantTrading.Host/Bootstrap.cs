namespace QuantTrading.Host;

public static class Bootstrap
{
    public static int Run(TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(output);
        output.WriteLine("Serengeti foundation ready. Trading is not implemented.");
        return 0;
    }
}
