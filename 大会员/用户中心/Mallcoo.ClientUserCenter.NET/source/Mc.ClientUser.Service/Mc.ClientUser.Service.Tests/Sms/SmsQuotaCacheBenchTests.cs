using System.Collections.Concurrent;
using System.Configuration;
using System.Diagnostics;
using Mc.ClientUser.Business;
using Mc.ClientUser.Cache;
using StackExchange.Redis;
using Xunit;
using Xunit.Abstractions;

namespace Mc.ClientUser.Service.Tests.Sms
{
    [CollectionDefinition("SmsQuotaBench", DisableParallelization = true)]
    public class SmsQuotaBenchCollection
    {
    }

    /// <summary>
    /// 短窗/失败锁 Redis + Mongo 日额。默认跳过；SMSQUOTA_BENCH=1 启用。
    /// 限额来自独立 appsettings.SmsQuota*.json，经 SmsQuotaTestConfig 写入 AppSettings。
    /// </summary>
    [Collection("SmsQuotaBench")]
    [Trait("Category", "Bench")]
    public class SmsQuotaCacheBenchTests
    {
        private const long MallId = 12066;
        private const int TargetQps = 10;
        private const int MaxInFlight = 4;
        private const int SmsType = 1;

        private const int ProdWindowSeconds = 600;
        private const int ProdWindowMax = 10;
        private const int ProdFailMax = 5;
        private const int ProdFailTtlSeconds = 600;

        private readonly ITestOutputHelper _output;

        public SmsQuotaCacheBenchTests(ITestOutputHelper output)
        {
            _output = output;
        }

        private static bool BenchEnabled =>
            string.Equals(Environment.GetEnvironmentVariable("SMSQUOTA_BENCH"), "1", StringComparison.Ordinal);

        private static bool CleanupEnabled =>
            string.Equals(Environment.GetEnvironmentVariable("SMSQUOTA_BENCH_CLEANUP"), "1", StringComparison.Ordinal);

        private bool SkipIfDisabled()
        {
            if (BenchEnabled)
            {
                return false;
            }

            _output.WriteLine("skipped: set SMSQUOTA_BENCH=1 to run");
            return true;
        }

        private static void UseProdLikeConfig() => SmsQuotaTestConfig.Load("appsettings.SmsQuota.json");
        private static void UseElevatedConfig() => SmsQuotaTestConfig.Load("appsettings.SmsQuota.Elevated.json");
        private static void UseDayMax3Config() => SmsQuotaTestConfig.Load("appsettings.SmsQuota.DayMax3.json");

        [Fact]
        public async Task Limit_WindowMax_ProdLike()
        {
            if (SkipIfDisabled())
            {
                return;
            }

            UseProdLikeConfig();
            Assert.Equal("10", ConfigurationManager.AppSettings["SmsQuota:WindowMax"]);
            var mobile = NewMobile();
            try
            {
                for (var i = 0; i < ProdWindowMax; i++)
                {
                    Assert.True(await SmsQuotaCache.Instance.TryAcquireSendAsync(MallId, mobile), $"acquire #{i + 1} should ok");
                }

                Assert.False(await SmsQuotaCache.Instance.TryAcquireSendAsync(MallId, mobile));
                AssertWinKeyHasTtl(mobile, expectWinTtlMaxSec: ProdWindowSeconds);
            }
            finally
            {
                await MaybeCleanupWinKeysAsync(new[] { mobile });
            }
        }

        [Fact]
        public async Task Limit_DayMax_Mongo()
        {
            if (SkipIfDisabled())
            {
                return;
            }

            UseDayMax3Config();
            Assert.Equal("3", ConfigurationManager.AppSettings["SmsQuota:DayMax"]);
            const int dayMax = 3;
            var mobile = NewMobile();
            try
            {
                for (var i = 0; i < dayMax; i++)
                {
                    Assert.True(await SmsSendDayQuotaBusiness.TryAcquireAsync(MallId, mobile), $"day acquire #{i + 1} should ok");
                }

                Assert.False(await SmsSendDayQuotaBusiness.TryAcquireAsync(MallId, mobile));
            }
            finally
            {
                UseProdLikeConfig();
            }
        }

        [Fact]
        public async Task Limit_VerifyFailLock_ProdLike()
        {
            if (SkipIfDisabled())
            {
                return;
            }

            UseProdLikeConfig();
            var mobile = NewMobile();
            try
            {
                Assert.False(await SmsQuotaCache.Instance.IsVerifyLockedAsync(MallId, mobile, SmsType));

                for (var i = 0; i < ProdFailMax - 1; i++)
                {
                    await SmsQuotaCache.Instance.IncrVerifyFailAsync(MallId, mobile, SmsType);
                    Assert.False(await SmsQuotaCache.Instance.IsVerifyLockedAsync(MallId, mobile, SmsType), $"fail#{i + 1} should not lock");
                }

                await SmsQuotaCache.Instance.IncrVerifyFailAsync(MallId, mobile, SmsType);
                Assert.True(await SmsQuotaCache.Instance.IsVerifyLockedAsync(MallId, mobile, SmsType));
                AssertFailKeyHasTtl(mobile, expectTtlMaxSec: ProdFailTtlSeconds);

                await SmsQuotaCache.Instance.ClearVerifyFailAsync(MallId, mobile, SmsType);
                Assert.False(await SmsQuotaCache.Instance.IsVerifyLockedAsync(MallId, mobile, SmsType));

                await SmsQuotaCache.Instance.IncrVerifyFailAsync(MallId, mobile, SmsType);
                AssertFailKeyHasTtl(mobile, expectTtlMaxSec: ProdFailTtlSeconds);
            }
            finally
            {
                await MaybeCleanupFailKeysAsync(new[] { mobile });
            }
        }

        [Fact]
        public async Task Hammer_SameMobile_ProdLimits_10qps()
        {
            if (SkipIfDisabled())
            {
                return;
            }

            UseProdLikeConfig();
            var mobile = NewMobile();
            var latenciesMs = new ConcurrentBag<double>();
            long ok = 0, limited = 0, error = 0;
            const int durationSeconds = 30;

            try
            {
                await RunAtRateAsync(durationSeconds, TargetQps, MaxInFlight, async () =>
                {
                    var sw = Stopwatch.StartNew();
                    try
                    {
                        var acquired = await SmsQuotaCache.Instance.TryAcquireSendAsync(MallId, mobile);
                        sw.Stop();
                        latenciesMs.Add(sw.Elapsed.TotalMilliseconds);
                        if (acquired)
                        {
                            Interlocked.Increment(ref ok);
                        }
                        else
                        {
                            Interlocked.Increment(ref limited);
                        }
                    }
                    catch
                    {
                        sw.Stop();
                        latenciesMs.Add(sw.Elapsed.TotalMilliseconds);
                        Interlocked.Increment(ref error);
                    }
                });

                WriteSummary($"Hammer sameMobile={mobile}", ok, limited, error, latenciesMs);
                Assert.True(error == 0, $"errors={error}");
                Assert.True(ok > 0 && ok <= ProdWindowMax, $"ok={ok} expected 1..{ProdWindowMax}");
                Assert.True(limited > 0, "should observe window limited responses");
                AssertWinKeyHasTtl(mobile, expectWinTtlMaxSec: ProdWindowSeconds);
            }
            finally
            {
                await MaybeCleanupWinKeysAsync(new[] { mobile });
            }
        }

        [Fact]
        public async Task Hammer_SameMobile_VerifyFail_10qps()
        {
            if (SkipIfDisabled())
            {
                return;
            }

            UseProdLikeConfig();
            var mobile = NewMobile();
            var latenciesMs = new ConcurrentBag<double>();
            long incrOk = 0, lockedTrue = 0, error = 0;
            const int durationSeconds = 15;

            try
            {
                await RunAtRateAsync(durationSeconds, TargetQps, MaxInFlight, async () =>
                {
                    var sw = Stopwatch.StartNew();
                    try
                    {
                        await SmsQuotaCache.Instance.IncrVerifyFailAsync(MallId, mobile, SmsType);
                        var locked = await SmsQuotaCache.Instance.IsVerifyLockedAsync(MallId, mobile, SmsType);
                        sw.Stop();
                        latenciesMs.Add(sw.Elapsed.TotalMilliseconds);
                        Interlocked.Increment(ref incrOk);
                        if (locked)
                        {
                            Interlocked.Increment(ref lockedTrue);
                        }
                    }
                    catch
                    {
                        sw.Stop();
                        latenciesMs.Add(sw.Elapsed.TotalMilliseconds);
                        Interlocked.Increment(ref error);
                    }
                });

                WriteSummary($"Hammer fail sameMobile={mobile}", incrOk, lockedTrue, error, latenciesMs);
                Assert.True(error == 0, $"errors={error}");
                Assert.True(incrOk >= ProdFailMax);
                Assert.True(lockedTrue > 0, "should observe locked=true after FailMax");
                Assert.True(await SmsQuotaCache.Instance.IsVerifyLockedAsync(MallId, mobile, SmsType));
                AssertFailKeyHasTtl(mobile, expectTtlMaxSec: ProdFailTtlSeconds);
            }
            finally
            {
                await MaybeCleanupFailKeysAsync(new[] { mobile });
            }
        }

        [Fact]
        public async Task Bench_RandomMobile_ElevatedLimits_10qps()
        {
            if (SkipIfDisabled())
            {
                return;
            }

            UseElevatedConfig();
            var mobiles = new ConcurrentBag<string>();
            var latenciesMs = new ConcurrentBag<double>();
            long ok = 0, limited = 0, error = 0;
            const int durationSeconds = 20;

            try
            {
                await RunAtRateAsync(durationSeconds, TargetQps, MaxInFlight, async () =>
                {
                    var mobile = NewMobile();
                    mobiles.Add(mobile);
                    var sw = Stopwatch.StartNew();
                    try
                    {
                        var acquired = await SmsQuotaCache.Instance.TryAcquireSendAsync(MallId, mobile);
                        sw.Stop();
                        latenciesMs.Add(sw.Elapsed.TotalMilliseconds);
                        if (acquired)
                        {
                            Interlocked.Increment(ref ok);
                        }
                        else
                        {
                            Interlocked.Increment(ref limited);
                        }
                    }
                    catch
                    {
                        sw.Stop();
                        latenciesMs.Add(sw.Elapsed.TotalMilliseconds);
                        Interlocked.Increment(ref error);
                    }
                });

                WriteSummary("RandomMobile elevated", ok, limited, error, latenciesMs);
                Assert.True(error == 0, $"errors={error}");
                Assert.True(ok > 0);
                Assert.Equal(0, limited);

                foreach (var m in mobiles.Take(5))
                {
                    AssertWinKeyHasTtl(m, expectWinTtlMaxSec: ProdWindowSeconds);
                }
            }
            finally
            {
                UseProdLikeConfig();
                await MaybeCleanupWinKeysAsync(mobiles);
            }
        }

        [Fact]
        public async Task Bench_Mixed_AcquireAndFail_10qps()
        {
            if (SkipIfDisabled())
            {
                return;
            }

            UseProdLikeConfig();
            var mobiles = new ConcurrentBag<string>();
            var latenciesMs = new ConcurrentBag<double>();
            long ok = 0, limited = 0, error = 0;
            const int durationSeconds = 20;

            try
            {
                await RunAtRateAsync(durationSeconds, TargetQps, MaxInFlight, async () =>
                {
                    var mobile = NewMobile();
                    mobiles.Add(mobile);
                    var sw = Stopwatch.StartNew();
                    try
                    {
                        var acquired = await SmsQuotaCache.Instance.TryAcquireSendAsync(MallId, mobile);
                        await SmsQuotaCache.Instance.IncrVerifyFailAsync(MallId, mobile, SmsType);
                        _ = await SmsQuotaCache.Instance.IsVerifyLockedAsync(MallId, mobile, SmsType);
                        sw.Stop();
                        latenciesMs.Add(sw.Elapsed.TotalMilliseconds);
                        if (acquired)
                        {
                            Interlocked.Increment(ref ok);
                        }
                        else
                        {
                            Interlocked.Increment(ref limited);
                        }
                    }
                    catch
                    {
                        sw.Stop();
                        latenciesMs.Add(sw.Elapsed.TotalMilliseconds);
                        Interlocked.Increment(ref error);
                    }
                });

                WriteSummary("Mixed acquire+fail", ok, limited, error, latenciesMs);
                Assert.True(error == 0, $"errors={error}");
                Assert.True(ok > 0);

                foreach (var m in mobiles.Take(5))
                {
                    AssertWinKeyHasTtl(m, expectWinTtlMaxSec: ProdWindowSeconds);
                    AssertFailKeyHasTtl(m, expectTtlMaxSec: ProdFailTtlSeconds);
                }
            }
            finally
            {
                await MaybeCleanupWinKeysAsync(mobiles);
                await MaybeCleanupFailKeysAsync(mobiles);
            }
        }

        [Fact]
        public async Task Verify_ScanUserSmsKeys_AllHaveTtl()
        {
            if (SkipIfDisabled())
            {
                return;
            }

            UseProdLikeConfig();
            var seedMobile = NewMobile();
            try
            {
                Assert.True(await SmsQuotaCache.Instance.TryAcquireSendAsync(MallId, seedMobile));
                await SmsQuotaCache.Instance.IncrVerifyFailAsync(MallId, seedMobile, SmsType);
                AssertWinKeyHasTtl(seedMobile, expectWinTtlMaxSec: ProdWindowSeconds);
                AssertFailKeyHasTtl(seedMobile, expectTtlMaxSec: ProdFailTtlSeconds);

                var db = new CacheBase().Database;
                var mux = db.Multiplexer;
                var server = mux.GetServer(mux.GetEndPoints()[0]);
                var keys = server.Keys(db.Database, pattern: "user:sms:*", pageSize: 500).ToList();

                _output.WriteLine($"user:sms:* count={keys.Count}");
                Assert.True(keys.Count > 0);

                var dead = new List<string>();
                var sample = new List<string>();
                foreach (var key in keys.OrderBy(k => k.ToString()))
                {
                    var ttl = db.KeyTimeToLive(key);
                    var val = db.StringGet(key);
                    var line = $"{key}\tTTL={(ttl.HasValue ? ((int)ttl.Value.TotalSeconds) + "s" : "NONE")}\tVALUE={val}";
                    if (sample.Count < 40)
                    {
                        sample.Add(line);
                    }

                    if (!ttl.HasValue || ttl.Value <= TimeSpan.Zero)
                    {
                        dead.Add(line);
                    }
                }

                foreach (var s in sample)
                {
                    _output.WriteLine(s);
                }

                if (keys.Count > sample.Count)
                {
                    _output.WriteLine($"... and {keys.Count - sample.Count} more keys");
                }

                Assert.True(dead.Count == 0, "dead keys (no TTL):\n" + string.Join("\n", dead.Take(20)));
            }
            finally
            {
                await MaybeCleanupWinKeysAsync(new[] { seedMobile });
                await MaybeCleanupFailKeysAsync(new[] { seedMobile });
            }
        }

        private void AssertWinKeyHasTtl(string mobile, int expectWinTtlMaxSec)
        {
            var db = new CacheBase().Database;
            var winKey = (RedisKey)$"user:sms:quota:win:{MallId}:{mobile}";
            Assert.True(db.KeyExists(winKey), $"missing {winKey}");
            var winTtl = db.KeyTimeToLive(winKey);
            _output.WriteLine($"{winKey} TTL={FmtTtl(winTtl)} VALUE={db.StringGet(winKey)}");
            Assert.True(winTtl.HasValue && winTtl.Value > TimeSpan.Zero, $"win key has no TTL: {winKey}");
            Assert.True(winTtl.Value.TotalSeconds <= expectWinTtlMaxSec + 5, $"win TTL too large: {winTtl}");
        }

        private void AssertFailKeyHasTtl(string mobile, int expectTtlMaxSec)
        {
            var db = new CacheBase().Database;
            var failKey = (RedisKey)$"user:sms:fail:{MallId}:{mobile}:{SmsType}";
            Assert.True(db.KeyExists(failKey), $"missing {failKey}");
            var ttl = db.KeyTimeToLive(failKey);
            _output.WriteLine($"{failKey} TTL={FmtTtl(ttl)} VALUE={db.StringGet(failKey)}");
            Assert.True(ttl.HasValue && ttl.Value > TimeSpan.Zero, $"fail key has no TTL: {failKey}");
            Assert.True(ttl.Value.TotalSeconds <= expectTtlMaxSec + 5, $"fail TTL too large: {ttl}");
        }

        private static string FmtTtl(TimeSpan? ttl) =>
            ttl.HasValue ? ((int)ttl.Value.TotalSeconds) + "s" : "NONE";

        private void WriteSummary(string name, long ok, long limitedOrLocked, long error, ConcurrentBag<double> latenciesMs)
        {
            var arr = latenciesMs.OrderBy(x => x).ToArray();
            double P(double q) => arr.Length == 0 ? 0 : arr[Math.Min(arr.Length - 1, (int)(q * (arr.Length - 1)))];
            _output.WriteLine(
                $"{name}: samples={arr.Length} ok={ok} limitedOrLocked={limitedOrLocked} error={error} " +
                $"p50={P(0.50):F1}ms p99={P(0.99):F1}ms max={P(1.0):F1}ms (qps≈{TargetQps})");
        }

        private static string NewMobile()
        {
            return string.Create(11, Random.Shared, (span, rng) =>
            {
                span[0] = '1';
                span[1] = (char)('3' + rng.Next(0, 7));
                for (var i = 2; i < 11; i++)
                {
                    span[i] = (char)('0' + rng.Next(0, 10));
                }
            });
        }

        private static async Task RunAtRateAsync(int durationSeconds, int qps, int maxInFlight, Func<Task> op)
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(durationSeconds));
            using var gate = new SemaphoreSlim(maxInFlight, maxInFlight);
            var interval = TimeSpan.FromMilliseconds(1000.0 / qps);
            var pending = new ConcurrentBag<Task>();
            var wall = Stopwatch.StartNew();

            try
            {
                while (!cts.IsCancellationRequested)
                {
                    var slotStart = wall.Elapsed;
                    await gate.WaitAsync(cts.Token).ConfigureAwait(false);
                    var task = Task.Run(async () =>
                    {
                        try
                        {
                            await op().ConfigureAwait(false);
                        }
                        finally
                        {
                            gate.Release();
                        }
                    });
                    pending.Add(task);

                    var delay = interval - (wall.Elapsed - slotStart);
                    if (delay > TimeSpan.Zero)
                    {
                        try
                        {
                            await Task.Delay(delay, cts.Token).ConfigureAwait(false);
                        }
                        catch (OperationCanceledException)
                        {
                            break;
                        }
                    }
                }
            }
            catch (OperationCanceledException)
            {
            }

            await Task.WhenAll(pending).ConfigureAwait(false);
        }

        private async Task MaybeCleanupWinKeysAsync(IEnumerable<string> mobiles)
        {
            if (!CleanupEnabled)
            {
                return;
            }

            var db = new CacheBase().Database;
            var keys = mobiles.Distinct().Select(m => (RedisKey)$"user:sms:quota:win:{MallId}:{m}").ToArray();
            const int batch = 200;
            for (var i = 0; i < keys.Length; i += batch)
            {
                await db.KeyDeleteAsync(keys.Skip(i).Take(batch).ToArray()).ConfigureAwait(false);
            }
        }

        private async Task MaybeCleanupFailKeysAsync(IEnumerable<string> mobiles)
        {
            if (!CleanupEnabled)
            {
                return;
            }

            var db = new CacheBase().Database;
            var keys = mobiles.Distinct()
                .Select(m => (RedisKey)$"user:sms:fail:{MallId}:{m}:{SmsType}")
                .ToArray();
            const int batch = 200;
            for (var i = 0; i < keys.Length; i += batch)
            {
                await db.KeyDeleteAsync(keys.Skip(i).Take(batch).ToArray()).ConfigureAwait(false);
            }
        }
    }
}
