using ShoppingMall.CMS.Repository.Redis;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Core
{
    /// <summary>
    /// redis操作service
    /// </summary>
    public class RedisService
    {
        #region GetInstance
        private static Lazy<RedisService> _instance = new Lazy<RedisService>(() => new RedisService());

        public static RedisService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private ShoppingCMSRepository_Redis redis_Rep => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();

        /// <summary>
        /// 加锁
        /// </summary>
        /// <param name="value"></param>
        /// <param name="prefix"></param>
        /// <param name="seconds"></param>
        /// <returns></returns>
        public bool LockTake(string value, string prefix, int seconds = 20)
        {
            return redis_Rep.LockeTake(value, prefix, seconds);
        }

        /// <summary>
        /// 解锁
        /// </summary>
        /// <param name="value"></param>
        /// <param name="prefix"></param>
        public void LockRelease(string value, string prefix)
        {
            redis_Rep.LockRelease(value, prefix);
        }
    }
}
