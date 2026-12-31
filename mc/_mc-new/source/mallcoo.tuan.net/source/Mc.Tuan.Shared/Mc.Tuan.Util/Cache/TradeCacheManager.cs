using CacheManager.Core;
using CacheManager.Core.Internal;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace Mc.Tuan.Util.Cache
{
    public class TradeCacheManager
    {
        readonly Log _log = new Log(nameof(TradeCacheManager));
        private static IDistributedCache distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();
        private ICacheManager<string> cacheRuntime;
        private TradeCacheConfig config;
        const string NullValue = "nil";//这个值表示内容不是空，但是缓存的数据为空

        public TradeCacheManager(TradeCacheConfig tradeCacheConfig)
        {
            cacheRuntime = CacheFactory.Build<string>("myCache", settings =>
            {
                settings.WithUpdateMode(CacheUpdateMode.None)
                    .WithSystemRuntimeCacheHandle("inProcessCache");
                 //  .EnableStatistics();
                //   .EnablePerformanceCounters();
                //.And
                //.WithRedisConfiguration("redis", config =>//Redis缓存配置
                //{
                //    config.WithAllowAdmin()
                //    .WithDatabase(0)
                //    .WithEndpoint("10.13.28.69", 6379);
                //})
                //.WithMaxRetries(1000)//尝试次数
                //.WithRetryTimeout(100)//尝试超时时间
                //.WithRedisBackplane("redis")//redis使用Back Plate
                //.WithRedisCacheHandle("redis", true);//redis缓存handle;//内存缓存Handle;
            });
            config = tradeCacheConfig;
        }

        /// <summary>
        /// 设置缓存数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="data"></param>
        /// <param name="seconds"></param>
        /// <returns></returns>
        public void SetCache<T>(string key, T data, double seconds)
        {
            string cacheReal = JsonConvert.SerializeObject(data);
            var updateCacheItem = new CacheItem<string>(key, config.Region, cacheReal, ExpirationMode.Absolute, TimeSpan.FromSeconds(seconds));
            cacheRuntime.AddOrUpdate(updateCacheItem, v => cacheReal);
            distributedCache.Set(key, cacheReal, TimeSpan.FromSeconds(seconds));
        }

        /// <summary>
        /// 设置缓存数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="data"></param>
        /// <param name="seconds"></param>
        /// <returns></returns>
        public void SetCache<T>(Dictionary<string, T> dict, double seconds)
        {
            Dictionary<string, string> keyValues = new Dictionary<string, string>();
            foreach (var item in dict)
            {
                var cacheString = JsonConvert.SerializeObject(item.Value);
                var updateCacheItem = new CacheItem<string>(item.Key, config.Region, cacheString, ExpirationMode.Absolute, TimeSpan.FromSeconds(seconds));
                cacheRuntime.AddOrUpdate(updateCacheItem, v => cacheString);
                keyValues.Add(item.Key, JsonConvert.SerializeObject(item.Value));
            }
            distributedCache.Set(keyValues, TimeSpan.FromSeconds(seconds));
        }


        /// <summary>
        /// 缓存数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="func"></param>
        /// <param name="seconds"></param>
        /// <returns></returns>
        public async Task<T> GetCache<T>(string key, Func<Task<T>> func, double seconds, bool useCache = true) where T : class
        {
            if (!useCache)
            {
                return await func();//这边暂时不缓存对象，支持返回
            }
            var resultString = cacheRuntime.Get<string>(key, config.Region);
            if (resultString == NullValue)
            {
                return null;
            }
            if (!string.IsNullOrEmpty(resultString))
            {
                var result = JsonConvert.DeserializeObject<T>(resultString);// Parse<T>(resultString);
                return result;
            }
            resultString = distributedCache.Get(key);
            if (resultString == NullValue)
            {
                return null;
            }
            if (!string.IsNullOrEmpty(resultString))
            {
                var result = JsonConvert.DeserializeObject<T>(resultString);// Parse<T>(resultString);
                //更新本地缓存中的值
                var updateCacheItemFromDistribute = new CacheItem<string>(key, config.Region, resultString, ExpirationMode.Absolute, TimeSpan.FromSeconds(seconds));
                cacheRuntime.AddOrUpdate(updateCacheItemFromDistribute, v => resultString);
                return result;
            }

            //进行取数据操作
            var resultFromReal = await func();
            var cacheReal = NullValue;
            if (resultFromReal != null)
            {
                cacheReal = JsonConvert.SerializeObject(resultFromReal);
            }
            var updateCacheItem = new CacheItem<string>(key, config.Region, cacheReal, ExpirationMode.Absolute, TimeSpan.FromSeconds(seconds));
            cacheRuntime.AddOrUpdate(updateCacheItem, v => cacheReal);
            distributedCache.Set(key, cacheReal, TimeSpan.FromSeconds(seconds));
            return resultFromReal;
        }

        /// <summary>
        /// 缓存数据,只取缓存中的数据，不访问数据库
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="func"></param>
        /// <param name="seconds"></param>
        /// <returns></returns>
        public T GetMemoryCache<T>(string key, double seconds) where T : class
        {
            var resultString = cacheRuntime.Get<string>(key, config.Region);
            if (resultString == NullValue)
            {
                return null;
            }
            if (!string.IsNullOrEmpty(resultString))
            {
                var result = JsonConvert.DeserializeObject<T>(resultString);// Parse<T>(resultString);
                return result;
            }
            resultString = distributedCache.Get(key);
            if (resultString == NullValue)
            {
                return null;
            }
            if (!string.IsNullOrEmpty(resultString))
            {
                var result = JsonConvert.DeserializeObject<T>(resultString);// Parse<T>(resultString);
                //更新本地缓存中的值
                var updateCacheItemFromDistribute = new CacheItem<string>(key, config.Region, resultString, ExpirationMode.Absolute, TimeSpan.FromSeconds(seconds));
                cacheRuntime.AddOrUpdate(updateCacheItemFromDistribute, v => resultString);
                return result;
            }

            return null;
        }

        /// <summary>
        /// 获取统计数据
        /// </summary>
        /// <returns></returns>
        public List<string> GetStatistics()
        {
            List<string> strs = new List<string>();
            foreach (var handle in cacheRuntime.CacheHandles)
            {
                var stats = handle.Stats;
                strs.Add(string.Format(
                "Items: {0}, Hits: {1}, Miss: {2}, Remove: {3}, ClearRegion: {4}, Clear: {5}, Adds: {6}, Puts: {7}, Gets: {8}",
                stats.GetStatistic(CacheStatsCounterType.Items),
                stats.GetStatistic(CacheStatsCounterType.Hits),
                stats.GetStatistic(CacheStatsCounterType.Misses),
                stats.GetStatistic(CacheStatsCounterType.RemoveCalls),
                stats.GetStatistic(CacheStatsCounterType.ClearRegionCalls),
                stats.GetStatistic(CacheStatsCounterType.ClearCalls),
                stats.GetStatistic(CacheStatsCounterType.AddCalls),
                stats.GetStatistic(CacheStatsCounterType.PutCalls),
                stats.GetStatistic(CacheStatsCounterType.GetCalls)
                ));
            }
            return strs;
        }
    }
}
