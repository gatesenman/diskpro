using DiskPro.Core.Logging;
using DiskPro.Core.Optimization;
using DiskPro.Core.Safety;
using DiskPro.Core.Scanning;
using DiskPro.Core.Util;
using Xunit;

namespace DiskPro.Tests;

public class LeftoverGuardsTests
{
    private static SafetyGuard OpenGuard() => new(Array.Empty<string>(), Array.Empty<string>());

    [Fact]
    public void Format_LongMinValue_DoesNotOverflow()
    {
        var s = SizeFormatter.Format(long.MinValue);
        Assert.StartsWith("-", s);
        Assert.False(string.IsNullOrWhiteSpace(s[1..]));
        Assert.Equal("-1.00 KB", SizeFormatter.Format(-1024));
    }

    [Fact]
    public void TryParse_RejectsMagnitudesThatOverflowInt64()
    {
        Assert.False(SizeFormatter.TryParse("10000PB", out _));
        Assert.False(SizeFormatter.TryParse("99999PB", out _));
        Assert.True(SizeFormatter.TryParse("8PB", out var b));
        Assert.Equal(8L << 50, b);
    }
}
