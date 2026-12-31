using Mc.Park.Service.ContractModel;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.CacheUtil
{
    /// <summary>
    /// An implementation of <see cref="IDataCache"/> which uses a dictionary to cache values in memory.
    /// </summary>
    public class InMemDataCache<TData>
    {
        private static readonly TimeSpan DefaultTtl = TimeSpan.FromMinutes(5);

        private readonly TimeSpan _ttl;
        private readonly ConcurrentDictionary<string, CacheEntry<TData>> _cache = new ConcurrentDictionary<string, CacheEntry<TData>>();

        /// <summary>
        /// Initialize a new instance of <see cref="InMemDataCache"/> using the default TTL.
        /// </summary>
        public InMemDataCache()
            : this(DefaultTtl)
        {

        }

        /// <summary>
        /// Initialize a new instance of <see cref="InMemDataCache"/> using a specified TTL.
        /// </summary>
        /// <param name="ttl">
        /// The time-to-live (TTL) of value saved into the cache. Zero or negative value indicates that values shall never expire.
        /// </param>
        public InMemDataCache(TimeSpan ttl)
        {
            _ttl = ttl;
        }

        /// <summary>
        /// The time-to-live (TTL) of value saved into the cache.
        /// </summary>
        public TimeSpan Ttl
        {
            get
            {
                return _ttl;
            }
        }

        /// <summary>
        /// Save a key-value pair into the cache using the global TTL settings.
        /// Existed value associated with the specified key shall be overwritten.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void Set(string key, TData value)
        {
            Set(key, value, _ttl);
        }

        /// <summary>
        /// Save a key-value pair into the cache using the global TTL settings.
        /// Existed value associated with the specified key shall be overwritten.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="ttl">
        /// The time-to-live (TTL) of value saved into the cache. Zero or negative value indicates that values shall never expire.
        /// </param>
        public void Set(string key, TData value, TimeSpan ttl)
        {
            var expirationTime = ttl <= TimeSpan.Zero ? DateTime.MinValue : DateTime.Now.Add(ttl);
            var result = new CacheEntry<TData>(value, expirationTime);
            _cache.AddOrUpdate(key, result, (k, o) => result);
        }

        /// <summary>
        /// 获取缓存时，发现缓存过期则删除过期的缓存，
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public TData Get(string key)
        {
            CacheEntry<TData> entry;
            if (!_cache.TryGetValue(key, out entry))
            {
                return default(TData);
            }

            if (entry.ExpirationTime == DateTime.MinValue || DateTime.Now < entry.ExpirationTime)
            {
                return entry.Value;
            }

            CacheEntry<TData> old;
            _cache.TryRemove(key, out old);
            return default(TData);
        }

        /// <summary>
        /// 
        /// </summary>
        public void PurgeExpiredEntries()
        {
            foreach (var key in _cache.Keys)
            {
                Get(key);
            }

        }


        /// <summary>
        /// 缓存数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="func"></param>
        /// <param name="seconds"></param>
        /// <returns></returns>
        public async Task<TData> GetCache(string key, Func<Task<TData>> func, double seconds = 60 * 5, bool useCache = true) 
        {
            if (!useCache)
            {
                return await func(); //直接返回
            }
            TData res = ParkLocalCache<TData>.Instance().Get(key);
            if (res != null)
            {
                return res;
            }
            //进行取数据操作
            var result = await func();
            if (result != null)
            {
                ParkLocalCache<TData>.Instance().Set(key, result, TimeSpan.FromSeconds(seconds));
            }
            return result;
        }


        public async Task<string> GetAll()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"{_cache.Keys.Count}");
            foreach (var key in _cache.Keys)
            {
                TData res = ParkLocalCache<TData>.Instance().Get(key);
                if (res != null)
                {
                    CacheEntry<TData> entry;
                    if (!_cache.TryGetValue(key, out entry))
                    {
                        sb.Append($"{key}!!!:");
                    }
                    else
                    {
                        sb.Append($"{key}:{entry.ExpirationTime}");
                    }
                    if (sb.Length > 5000)
                    {
                        break;
                    }    
                }
            }
            return sb.ToString();
        }
    }
}
