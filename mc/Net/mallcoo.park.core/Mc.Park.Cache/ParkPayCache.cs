using Mc.CacheEntity;
using Raven.CacheClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Cache
{
    public class ParkPayCache
    {
        private CacheBase redisCacheClient;
        private static Lazy<ParkPayCache> _instance = new Lazy<ParkPayCache>(() => new ParkPayCache());
        public static ParkPayCache Instance
        {
            get
            {
                return _instance.Value;
            }
        }
        private ParkPayCache()
        {
            redisCacheClient = new CacheBase();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool Remove(string key)
        {
            return redisCacheClient.Remove(ParkPayCache_CE.GetKey(key));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public Task<bool> RemoveAsync(string key)
        {
            return redisCacheClient.RemoveAsync(ParkPayCache_CE.GetKey(key));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheEntity"></param>
        /// <returns></returns>
        public Task<bool> SetAsync(ParkPayCache_CE cacheEntity, DateTimeOffset expiresAt)
        {
            //var ts = TimeSpan.FromSeconds(cacheEntity.Timeout);
            return redisCacheClient.SetAsync<ParkPayCache_CE>(ParkPayCache_CE.GetKey(cacheEntity.Key), cacheEntity, expiresAt);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheEntity"></param>
        /// <returns></returns>
        public bool Set(ParkPayCache_CE cacheEntity, DateTimeOffset expiresAt)
        {
            //var ts = TimeSpan.FromSeconds(cacheEntity.Timeout);
            return redisCacheClient.Set<ParkPayCache_CE>(ParkPayCache_CE.GetKey(cacheEntity.Key), cacheEntity, expiresAt);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<ParkPayCache_CE> GetAsync(string key)
        {
            var res = await redisCacheClient.GetAsync<ParkPayCache_CE>(ParkPayCache_CE.GetKey(key));
            if (res != null)
            {
                res.Key = key;
            }
            return res;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public ParkPayCache_CE Get(string key)
        {
            var res = redisCacheClient.Get<ParkPayCache_CE>(ParkPayCache_CE.GetKey(key));
            if (res != null)
            {
                res.Key = key;
            }
            return res;
        }
    }
}
