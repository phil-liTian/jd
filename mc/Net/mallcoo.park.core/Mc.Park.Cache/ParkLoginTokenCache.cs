using Mc.CacheEntity;
using Raven.CacheClient;
using System;
using System.Threading.Tasks;

namespace Mc.Park.Cache
{
    public class ParkLoginTokenCache
    {
        private CacheBase redisCacheClient;
        private static Lazy<ParkLoginTokenCache> _instance = new Lazy<ParkLoginTokenCache>(() => new ParkLoginTokenCache());
        public static ParkLoginTokenCache Instance
        {
            get
            {
                return _instance.Value;
            }
        }
        private ParkLoginTokenCache()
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
            return redisCacheClient.Remove(ParkLoginToken_CE.GetKey(key));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public Task<bool> RemoveAsync(string key)
        {
            return redisCacheClient.RemoveAsync(ParkLoginToken_CE.GetKey(key));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheEntity"></param>
        /// <returns></returns>
        public Task<bool> SetAsync(ParkLoginToken_CE cacheEntity, DateTimeOffset expiresAt)
        {
            //var ts = TimeSpan.FromSeconds(cacheEntity.Timeout);
            return redisCacheClient.SetAsync<ParkLoginToken_CE>(ParkLoginToken_CE.GetKey(cacheEntity.Key), cacheEntity, expiresAt);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheEntity"></param>
        /// <returns></returns>
        public bool Set(ParkLoginToken_CE cacheEntity, DateTimeOffset expiresAt)
        {
            //var ts = TimeSpan.FromSeconds(cacheEntity.Timeout);
            return redisCacheClient.Set<ParkLoginToken_CE>(ParkLoginToken_CE.GetKey(cacheEntity.Key), cacheEntity, expiresAt);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<ParkLoginToken_CE> GetAsync(string key)
        {
            var res = await redisCacheClient.GetAsync<ParkLoginToken_CE>(ParkLoginToken_CE.GetKey(key));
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
        public ParkLoginToken_CE Get(string key)
        {
            var res = redisCacheClient.Get<ParkLoginToken_CE>(ParkLoginToken_CE.GetKey(key));
            if (res != null)
            {
                res.Key = key;
            }
            return res;
        }
    }
}
