using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Repository;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Repository;
using System;
using System.Threading.Tasks;

namespace Mc.ClientUser.MP.Service
{
    /// <summary>
    /// AdvanceConfig 按 MallID 内存缓存（60s），供 HostApi Cs/Pos/模板等读取两开关与外币。
    /// </summary>
    public static class AdvanceConfigCache
    {
        private static readonly MemoryCache Cache = new MemoryCache(new MemoryCacheOptions());
        private static readonly TimeSpan Ttl = TimeSpan.FromSeconds(60);
        private static readonly object NullMarker = new object();

        private static AdvanceConfigRepo Repo => RepositoryContainer.Resolve<AdvanceConfigRepo>();

        /// <summary>
        /// 获取商场高级配置；无文档返回 null（两开关视为 false）。
        /// </summary>
        public static async Task<AdvanceConfig> GetAsync(long mallID)
        {
            if (mallID <= 0)
            {
                return null;
            }
            var key = "AdvanceConfig_" + mallID;
            if (Cache.TryGetValue(key, out object boxed))
            {
                return boxed == NullMarker ? null : boxed as AdvanceConfig;
            }
            var cfg = await Repo.GetAsync(t => t.MallID == mallID);
            Cache.Set(key, (object)cfg ?? NullMarker, new MemoryCacheEntryOptions().SetAbsoluteExpiration(Ttl));
            return cfg;
        }

        public static bool IsPosSalesVerifyEnabled(AdvanceConfig cfg)
        {
            return cfg != null && cfg.PosSalesVerifyEnabled;
        }

        public static bool IsConsumeBonusCheckEnabled(AdvanceConfig cfg)
        {
            return cfg != null && cfg.ConsumeBonusCheckEnabled;
        }
    }
}
