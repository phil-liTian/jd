using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Cache
{
    public class BlowMallCache
    {
        private CacheBase CacheBase;
        #region Instance

        private static Lazy<BlowMallCache> _instance = new Lazy<BlowMallCache>(() => new BlowMallCache());
        public static BlowMallCache Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion
        private BlowMallCache()
        {
            CacheBase = new CacheBase();
        }
        /// <summary>
        /// 判断Mall是否锁定
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> BlowMallExists(long mallID)
        {
            string cache_Key = string.Format("{0}:{1}", "BlowMall", mallID);

            TimeSpan expiry = new TimeSpan(1, 0, 0);
            var lockstate = await CacheBase.Database.KeyExistsAsync(cache_Key);
            return lockstate;
        }
        /// <summary>
        /// Mall锁定，默认锁定15分钟
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> BlowMall(long mallID)
        {
            string cache_Key = string.Format("{0}:{1}", "BlowMall", mallID);

            TimeSpan expiry = new TimeSpan(0, 30, 0);
            var lockstate = await CacheBase.Database.LockTakeAsync(cache_Key, "lock", expiry);
            return lockstate;
        }

        /// <summary>
        /// 取消Mall锁定
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> CancleBlowMall(long mallID)
        {
            string cache_Key = string.Format("{0}:{1}", "BlowMall", mallID);

            TimeSpan expiry = new TimeSpan(0, 0, 2);
            var lockstate = await CacheBase.Database.KeyDeleteAsync(cache_Key);
            return lockstate;
        }
    }
}
