using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.Util
{
    /// <summary>
    /// MemoryCache操作工具类
    /// </summary>
    public class MemoryCacheUtil
    {
        #region Init
        private static readonly Lazy<MemoryCacheUtil> _lazy = new Lazy<MemoryCacheUtil>(() => { return new MemoryCacheUtil(); });
        public static MemoryCacheUtil GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private MemoryCacheUtil() { }
        #endregion

        private static ObjectCache cache = MemoryCache.Default;
        /// <summary>
        /// 从MemoryCache缓存中获取值（没有则创建缓存）
        /// </summary>
        /// <param name="cacheKey">缓存的键值</param>
        /// <param name="CreateEvent">获取缓存内容事件（当缓存为null时，从此处获取需要缓存的值）</param>
        /// <param name="cacheSeconds">需要缓存的时间（单位：秒，默认600秒）</param>
        /// <returns></returns>
        public object GetValue(string cacheKey, Func<object> CreateEvent, int cacheSeconds = 600)
        {
            var content = cache[cacheKey];
            if (content == null)
            {
                content = CreateEvent();
                if (content == null)
                {
                    return content;
                }
                var policy = new CacheItemPolicy() { AbsoluteExpiration = DateTime.Now.AddSeconds(cacheSeconds) };
                cache.Set(cacheKey, content, policy);
            }
            return content;
        }

        /// <summary>
        /// 从MemoryCache缓存中获取值（没有则创建缓存）
        /// </summary>
        /// <param name="cacheKey">缓存的键值</param>
        /// <param name="CreateEvent">获取缓存内容事件（当缓存为null时，从此处获取需要缓存的值）</param>
        /// <param name="cacheSeconds">需要缓存的时间（单位：秒，默认600秒）</param>
        /// <returns></returns>
        public async Task<object> GetValueAsync(string cacheKey, Func<Task<object>> CreateEvent, int cacheSeconds = 600)
        {
            var content = cache[cacheKey];
            if (content == null)
            {
                content = await CreateEvent();
                if (content == null)
                {
                    return content;
                }
                var policy = new CacheItemPolicy() { AbsoluteExpiration = DateTime.Now.AddSeconds(cacheSeconds) };
                cache.Set(cacheKey, content, policy);
            }
            return content;
        }
    }
}
