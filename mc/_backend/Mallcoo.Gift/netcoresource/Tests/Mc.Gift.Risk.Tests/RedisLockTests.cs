using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Mc.Gift.MP.ContractModel.Gift.Request;
using Mc.Gift.MP.Service;
using Mc.Gift.MP.Service.Gift;
using Mc.Gift.Entity;
using StackExchange.Redis;
using Xunit;

namespace Mc.Gift.Risk.Tests;
public class RedisLockTests
{
    [Fact]
    public async Task SameMallContendsImmediatelyAndReleasesForNextWrite()
    {
        // A fresh loopback-only Redis process. No application/environment connection is read.
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        var directory = Path.Combine(Path.GetTempPath(), "gift-risk-redis-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var start = new ProcessStartInfo("redis-server")
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        foreach (var value in new[]
        {
            "--bind",
            "127.0.0.1",
            "--port",
            port.ToString(),
            "--save",
            "",
            "--appendonly",
            "no",
            "--dir",
            directory
        }

        )
        {
            start.ArgumentList.Add(value);
        }

        using var process = Process.Start(start);
        var output = process.StandardOutput.ReadToEndAsync();
        var errors = process.StandardError.ReadToEndAsync();
        try
        {
            var ready = false;
            for (var attempt = 0; attempt < 100 && !process.HasExited; attempt++)
            {
                try
                {
                    using var socket = new TcpClient();
                    await socket.ConnectAsync(IPAddress.Loopback, port);
                    ready = true;
                    break;
                }
                catch (SocketException)
                {
                    await Task.Delay(25);
                }
            }

            Assert.True(ready, "Isolated redis-server did not start");
            var connection = $"127.0.0.1:{port},connectTimeout=1000,syncTimeout=1000,asyncTimeout=1000";
            using var first = new GiftRiskRuleWriteLock(connection, "0");
            using var second = new GiftRiskRuleWriteLock(connection, "0");
            await using (var owner = await first.TryAcquireAsync(7))
            {
                Assert.NotNull(owner);
                var watch = Stopwatch.StartNew();
                await using var contender = await second.TryAcquireAsync(7);
                Assert.Null(contender);
                Assert.True(watch.Elapsed < TimeSpan.FromSeconds(2));
                await using var differentMall = await second.TryAcquireAsync(8);
                Assert.NotNull(differentMall);
            }

            await using var next = await second.TryAcquireAsync(7);
            Assert.NotNull(next);
        }
        finally
        {
            if (!process.HasExited)
            {
                process.Kill();
            }

            await process.WaitForExitAsync();
            await Task.WhenAll(output, errors);
            Directory.Delete(directory, true);
        }
    }

    [Fact]
    public async Task RedisUnavailableRejectsWriteBeforeRuleRead()
    {
        using var writeLock = new GiftRiskRuleWriteLock("127.0.0.1:1,connectTimeout=100,connectRetry=0,syncTimeout=100,asyncTimeout=100", "0");
        var rules = new CountingRules();
        var service = new GiftRiskRuleService(rules, null, writeLock)
        {
            CurrentUser = new BaseService.User
            {
                IdentityType = 1,
                UserId = 1
            }
        };
        var response = await service.Delete(new Mc.Gift.MP.ContractModel.Base.BaseIDRequest { MallID = 7, ID = 1 });
        Assert.Equal(0, response.Code);
        Assert.Equal(0, rules.Reads);
    }

    [Fact]
    public async Task MissingConnectionReportsConfigKeyAndRejectsWrite()
    {
        using var writeLock = new GiftRiskRuleWriteLock(null, "0");
        var error = await Assert.ThrowsAsync<InvalidOperationException>(async () => await writeLock.TryAcquireAsync(7));
        Assert.Contains("Cache_Custom", error.Message);
        var rules = new CountingRules();
        var service = new GiftRiskRuleService(rules, null, writeLock)
        {
            CurrentUser = new BaseService.User { IdentityType = 1, UserId = 1 }
        };
        var response = await service.Delete(new Mc.Gift.MP.ContractModel.Base.BaseIDRequest { MallID = 7, ID = 1 });
        Assert.Equal(0, response.Code);
        Assert.Equal(0, rules.Reads);
    }

    private class CountingRules : Mc.Gift.Repository.GiftRiskRuleRepo
    {
        public int Reads;
        public CountingRules() : base(null, null)
        {
        }

        public override Task<GiftRiskRule> GetRuleAsync(long mallID, long id)
        {
            Reads++;
            return Task.FromResult<GiftRiskRule>(null);
        }
    }
}
