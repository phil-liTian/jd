using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.Custom.Util
{
   public static class CacheUtil
    {
        internal class CacheExpired
        {
            public DateTime ExpiredTime { get; set; }
            public object Data { get; set; }
        }

        private static ConcurrentDictionary<string, CacheExpired> cache = new ConcurrentDictionary<string, CacheExpired>();

        /// <summary>
        /// 获取缓存
        /// </summary>
        /// <param name="key">缓存key</param>
        /// <param name="action">如果没有缓存时能否获取到数据的函数</param>
        /// <param name="timeSpace">缓存保留时长</param>
        /// <returns></returns>
        public static async Task<Tresult> getCache<Tresult>(string key, Func<Task<Tresult>> action = null, int timeSpace = 10 * 60 * 1000)
        {
            Again:
            if (cache.ContainsKey(key))
            {
                if (cache[key].ExpiredTime >= DateTime.Now)
                {
                    return (Tresult)cache[key].Data;
                }
                else
                {
                   if (cache.TryRemove(key, out CacheExpired t))
                    {
                        goto Again;
                    }
                    else
                    {
                        return default(Tresult);
                    }
                }
            }
            else
            {
                Task<Tresult> To = action?.Invoke();
                if (To != null)
                {
                    object o = await To;
                    if (o != null)
                    {
                        cache.GetOrAdd(key, new CacheExpired() { Data= o, ExpiredTime=DateTime.Now.AddMilliseconds(timeSpace) });
                        return (Tresult)o;
                    }
                }
                return default(Tresult);
            }
        }

        public static void ClearCache(string key)
        {
            if (cache.ContainsKey(key))
            {
                cache.TryRemove(key, out CacheExpired temp);
            }
        }
    }
}
