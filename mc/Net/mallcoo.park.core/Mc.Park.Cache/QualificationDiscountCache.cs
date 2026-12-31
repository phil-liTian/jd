using Raven.CacheClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Cache
{
    public class QualificationDiscountCache
    {
        private DiscountCacheBase redisCacheClient;
        private static Lazy<QualificationDiscountCache> _instance = new Lazy<QualificationDiscountCache>(() => new QualificationDiscountCache());
        public static QualificationDiscountCache Instance
        {
            get
            {
                return _instance.Value;
            }
        }
        private QualificationDiscountCache()
        {
            redisCacheClient = new DiscountCacheBase();
        }


        private readonly string lockedKeyFormat = "McLocked_QualificationDiscountCache_{0}_{1}";
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="prefix"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        public bool LockTake(string value, string prefix, int second = 2)
        {
            if(string.IsNullOrEmpty(prefix))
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
    }
}
