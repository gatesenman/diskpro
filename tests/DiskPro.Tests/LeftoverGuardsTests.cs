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

    [Fact]
    public void FileMover_RejectsProtectedDestination()
    {
        using var t = new TempDir();
        var src = t.File("src/a.bin", 10);
        var dest = t.Dir("sys");
        var g = new SafetyGuard(new[] { dest }, Array.Empty<string>());
        var r = new FileMover(g, new NullLogger()).Move(new[] { src }, Path.GetDirectoryName(src)!, dest, dryRun: false);
        Assert.False(r[0].Success);
        Assert.Contains("保护", r[0].Reason);
        Assert.True(File.Exists(src));
    }

    [Fact]
    public void UserExclusion_HonorsBareFileName()
    {
        using var t = new TempDir();
        var secret = t.File("data/secret.txt", 100);
        var other = t.File("data/other.txt", 100);
        var g = OpenGuard();
        g.SetUserExclusions(new[] { "secret.txt" });
        Assert.NotNull(g.CheckDeletable(secret, new[] { t.Path }));
        Assert.Null(g.CheckDeletable(other, new[] { t.Path }));
    }

    [Fact]
    public void ParseSize_DoesNotWrapOverflowingMagnitudes()
    {
        Assert.Equal(0, SystemOptimizer.ParseSize("9000000 TB"));
        Assert.Equal(512L << 20, SystemOptimizer.ParseSize("512 MB"));
    }
}
