using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Cache
{
    /// <summary>
    ///唯一索引cache 解决接口连续重复调用问题
    /// </summary>
    public class ActiveMallCardCaChe
    {

        private CacheBase CacheBase;
        #region Instance

        private static Lazy<ActiveMallCardCaChe> _instance = new Lazy<ActiveMallCardCaChe>(() => new ActiveMallCardCaChe());
        public static ActiveMallCardCaChe Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion
        private ActiveMallCardCaChe()
        {
            CacheBase = new CacheBase();
            //CacheBase.ConnectionMultiplexer.PreserveAsyncOrder = false;
        }
        /// <summary>
        /// 判断激活会员卡缓存是否存在
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> ActiveMallCardCaCheExist(string key)
        {
            string cache_Key =string.Format("{0}:{1}", "ActiveMallCardCaChe", key);

            TimeSpan expiry = new TimeSpan(0, 0, 2);
            var lockstate = await CacheBase.Database.LockTakeAsync(cache_Key, "lock", expiry);
            if (!lockstate)
            {
                return true;
            }
            return false;
        }
    }
}
