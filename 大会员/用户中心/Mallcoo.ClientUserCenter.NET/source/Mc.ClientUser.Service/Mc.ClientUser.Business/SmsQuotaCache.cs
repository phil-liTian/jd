using System;
using System.Configuration;
using System.Threading.Tasks;
using Mc.ClientUser.Cache;
using StackExchange.Redis;

namespace Mc.ClientUser.Business
{
    /// <summary>
    /// 短信发码短窗额度与校验失败累计（仅 Redis）。
    /// 决策要点：
    /// 1) 短窗 win + 失败锁 fail 留 Redis（需原子 INCR+TTL，防爆破）；日额不进本类。
    /// 2) key 前缀 user:sms:*，与业务标识对齐。
    /// 3) INCR/首次 EXPIRE/超限 DECR 用 Lua，避免非原子竞态。
    /// 4) 配置只读 AppSettings（SmsQuota:Window* / SmsVerify:*），无进程内覆盖。
    /// </summary>
    public class SmsQuotaCache
    {
        private static readonly Lazy<SmsQuotaCache> _instance = new Lazy<SmsQuotaCache>(() => new SmsQuotaCache());
        public static SmsQuotaCache Instance => _instance.Value;

        /// <summary>
        /// KEYS[1]=win ARGV[1]=winTtlSec ARGV[2]=winMax
        /// 返回 1 成功；-1 短窗超限。
        /// </summary>
        private const string AcquireSendLua = @"
local win = redis.call('INCR', KEYS[1])
if win == 1 then
  redis.call('EXPIRE', KEYS[1], tonumber(ARGV[1]))
end
if win > tonumber(ARGV[2]) then
  redis.call('DECR', KEYS[1])
  return -1
end
return 1
";

        /// <summary>
        /// KEYS[1]=win；仅当 key 存在时 DECR，避免凭空写出负数。
        /// </summary>
        private const string ReleaseSendLua = @"
if redis.call('EXISTS', KEYS[1]) == 1 then
  return redis.call('DECR', KEYS[1])
end
return 0
";

        /// <summary>
        /// KEYS[1]=failKey ARGV[1]=ttlSec
        /// </summary>
        private const string IncrWithExpireLua = @"
local n = redis.call('INCR', KEYS[1])
if n == 1 then
  redis.call('EXPIRE', KEYS[1], tonumber(ARGV[1]))
end
return n
";

        private readonly CacheBase _cache;

        private SmsQuotaCache()
        {
            _cache = new CacheBase();
        }

        private static int Cfg(string key, int def)
        {
            var s = ConfigurationManager.AppSettings[key];
            return int.TryParse(s, out var v) && v > 0 ? v : def;
        }

        /// <summary>
        /// 发码前短窗占额。超限返回 false（对外文案由 SMSCodeEnum.VCodeSendTooFrequent 提供）。
        /// key: user:sms:quota:win:{mallId}:{mobile}
        /// </summary>
        public async Task<bool> TryAcquireSendAsync(long mallId, string mobile)
        {
            int winMax = Cfg("SmsQuota:WindowMax", 10);
            int winSec = Cfg("SmsQuota:WindowSeconds", 600);
            var winKey = (RedisKey)$"user:sms:quota:win:{mallId}:{mobile}";

            var result = await _cache.Database.ScriptEvaluateAsync(
                AcquireSendLua,
                new[] { winKey },
                new RedisValue[] { winSec, winMax });

            return (long)result != -1;
        }

        /// <summary>
        /// 日额占额失败或异常时回滚短窗计数（由 SMSService 编排调用）。
        /// </summary>
        public Task ReleaseSendAsync(long mallId, string mobile)
        {
            var winKey = (RedisKey)$"user:sms:quota:win:{mallId}:{mobile}";
            return _cache.Database.ScriptEvaluateAsync(ReleaseSendLua, new[] { winKey });
        }

        public async Task<bool> IsVerifyLockedAsync(long mallId, string mobile, int smsType)
        {
            int failMax = Cfg("SmsVerify:FailMax", 5);
            var v = await _cache.Database.StringGetAsync($"user:sms:fail:{mallId}:{mobile}:{smsType}");
            return v.HasValue && (int)v >= failMax;
        }

        public async Task IncrVerifyFailAsync(long mallId, string mobile, int smsType)
        {
            int ttl = Cfg("SmsVerify:FailTtlSeconds", 600);
            var key = (RedisKey)$"user:sms:fail:{mallId}:{mobile}:{smsType}";
            await _cache.Database.ScriptEvaluateAsync(
                IncrWithExpireLua,
                new[] { key },
                new RedisValue[] { ttl });
        }

        public Task ClearVerifyFailAsync(long mallId, string mobile, int smsType)
        {
            return _cache.Database.KeyDeleteAsync($"user:sms:fail:{mallId}:{mobile}:{smsType}");
        }
    }
}
