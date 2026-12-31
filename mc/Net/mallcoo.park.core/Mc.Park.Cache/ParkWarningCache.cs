using Mc.CacheEntity;
using Raven.CacheClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Cache
{
    public class ParkWarningCache
    {
        private CacheBase redisCacheClient;
        private static Lazy<ParkWarningCache> _instance = new Lazy<ParkWarningCache>(() => new ParkWarningCache());
        public static ParkWarningCache Instance
        {
            get
            {
                return _instance.Value;
            }
        }
        private ParkWarningCache()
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
            return redisCacheClient.Remove(ParkWarning_CE.GetKey(key));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public Task<bool> RemoveAsync(string key)
        {
            return redisCacheClient.RemoveAsync(ParkWarning_CE.GetKey(key));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheEntity"></param>
        /// <returns></returns>
        public Task<bool> SetAsync(ParkWarning_CE cacheEntity)
        {
            //var ts = TimeSpan.FromSeconds(cacheEntity.Timeout);
            return redisCacheClient.SetAsync<ParkWarning_CE>(ParkWarning_CE.GetKey(cacheEntity.Key), cacheEntity, cacheEntity.ExpireAt);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheEntity"></param>
        /// <returns></returns>
        public bool Set(ParkWarning_CE cacheEntity)
        {
            //var ts = TimeSpan.FromSeconds(cacheEntity.Timeout);
            return redisCacheClient.Set<ParkWarning_CE>(ParkWarning_CE.GetKey(cacheEntity.Key), cacheEntity, cacheEntity.ExpireAt);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<ParkWarning_CE> GetAsync(string key)
        {
            var res = await redisCacheClient.GetAsync<ParkWarning_CE>(ParkWarning_CE.GetKey(key));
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
        public ParkWarning_CE Get(string key)
        {
            var res = redisCacheClient.Get<ParkWarning_CE>(ParkWarning_CE.GetKey(key));
            if (res != null)
            {
                res.Key = key;
            }
            return res;
        }
    }
}
