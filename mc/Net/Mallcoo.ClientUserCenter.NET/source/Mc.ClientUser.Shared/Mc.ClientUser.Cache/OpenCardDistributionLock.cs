using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Cache
{
    public class OpenCardDistributionLock
    {
        private CacheBase CacheBase;

        #region Instance

        private static Lazy<OpenCardDistributionLock> _instance = new Lazy<OpenCardDistributionLock>(() => new OpenCardDistributionLock());
        public static OpenCardDistributionLock Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion
        private OpenCardDistributionLock()
        {
            CacheBase = new CacheBase();
            CacheBase.ConnectionMultiplexer.PreserveAsyncOrder = false;
        }
        /// <summary>
        /// 设置uid 的开卡分布式锁
        /// </summary>
        /// <param name="projecttype"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<bool> LockTake(long projecttype, long uid)
        {
            string token = "opencard";
            string key = string.Format("{0}_{1}", projecttype, uid);
            TimeSpan expiry = new TimeSpan(0, 0, 5);
            return await CacheBase.Database.LockTakeAsync(key, token, expiry);
        }
    }
}
