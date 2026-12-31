using Mc.CacheEntity;
using Raven.CacheClient;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Cache
{
    /// <summary>
    /// redis的客户端注意一定要在主项目中实例化，而且要加载配置
    /// 所以这个类到时候还得再改一遍
    /// 同时涉及所有使用redis的接口都要同步做修改
    /// </summary>
    public class ParkDiscountCache
    {
        private CacheBase redisCacheClient;
        private static Lazy<ParkDiscountCache> _instance = new Lazy<ParkDiscountCache>(() => new ParkDiscountCache());
        public static ParkDiscountCache Instance
        {
            get
            {
                return _instance.Value;
            }
        }
        private ParkDiscountCache()
        {
            redisCacheClient = new CacheBase();
        }

        private readonly string lockedKeyFormat = "McLocked_QualificationDiscountCache_{0}_{1}";


        public Task<bool> RemoveAsync(string key)
        {
            return redisCacheClient.RemoveAsync(ParkDiscountCache.GetKey(key));
        }

        public static string GetKey(string key)
        {
            return string.Format("{0}{1}", "mallcoopay:", key);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="prefix"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        public bool LockTake(string value, string prefix, int second = 2)
        {
            if (string.IsNullOrEmpty(prefix))
            {
                throw new Exception("请设置并发锁前缀");
            }
            string key = string.Format(lockedKeyFormat, prefix, value);
            return redisCacheClient.Database.LockTake(key, value, new TimeSpan(0, 0, second));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="prefix"></param>
        /// <returns></returns>
        public bool LockRelease(string value, string prefix)
        {
            if (string.IsNullOrEmpty(prefix))
            {
                throw new Exception("请设置并发锁前缀");
            }
            string key = string.Format(lockedKeyFormat, prefix, value);
            return redisCacheClient.Database.LockRelease(key, value);
        }
        public ParkDiscount_CE Get(string key)
        {
            var res = redisCacheClient.Get<ParkDiscount_CE>(ParkDiscount_CE.GetKey(key));
            if (res != null)
            {
                res.Key = key;
            }
            return res;
        }
        public Task<bool> SetAsync(ParkDiscount_CE cacheEntity)
        {
            return redisCacheClient.SetAsync<ParkDiscount_CE>(ParkDiscount_CE.GetKey(cacheEntity.Key), cacheEntity, cacheEntity.ExpireAt);
        }
    }
}
