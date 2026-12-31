using System;
using System.Threading.Tasks;
using Medallion.Threading.Redis;
using StackExchange.Redis;

namespace Mc.Gift.MP.Service.Gift
{
    public sealed class GiftRiskRuleWriteLock : IDisposable
    {
        private readonly Lazy<Task<ConnectionMultiplexer>> connection;
        private readonly int database;
        public GiftRiskRuleWriteLock(string connectionString, string databaseIndex)
        {
            database = int.TryParse(databaseIndex, out var value) ? value : 0;
            connection = new Lazy<Task<ConnectionMultiplexer>>(() =>
            {
                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    throw new InvalidOperationException("风控规则锁缺少 Redis 配置：Cache_Custom");
                }

                var options = ConfigurationOptions.Parse(connectionString);
                options.AbortOnConnectFail = false;
                return ConnectionMultiplexer.ConnectAsync(options);
            });
        }

        public async Task<RedisDistributedLockHandle> TryAcquireAsync(long mallID)
        {
            var client = await connection.Value;
            var writeLock = new RedisDistributedLock($"gift:risk:rule:{mallID}", client.GetDatabase(database));
            return await writeLock.TryAcquireAsync(TimeSpan.Zero);
        }

        public void Dispose()
        {
            if (connection.IsValueCreated && connection.Value.Status == TaskStatus.RanToCompletion)
            {
                connection.Value.Result.Dispose();
            }
        }
    }
}
