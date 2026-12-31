using Mc.CacheEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Cache
{
    /// <summary>
    /// 
    /// </summary>
    public class UserCenterSettingCache
    {
        private CacheBase CacheBase;
        private static TimeSpan ts = TimeSpan.FromHours(24 * 30);

        #region Instance

        private static Lazy<UserCenterSettingCache> _instance = new Lazy<UserCenterSettingCache>(() => new UserCenterSettingCache());
        public static UserCenterSettingCache Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        private UserCenterSettingCache()
        {
            CacheBase = new CacheBase();
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheEntity"></param>
        /// <returns></returns>
        public Task<bool> SetAsync(UserCenterSetting_CE cacheEntity)
        {
            return CacheBase.SetAsync<UserCenterSetting_CE>(UserCenterSetting_CE.GetKey(cacheEntity.MallID), cacheEntity, ts);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheEntity"></param>
        /// <returns></returns>
        public bool Set(UserCenterSetting_CE cacheEntity)
        {
            return CacheBase.Set<UserCenterSetting_CE>(UserCenterSetting_CE.GetKey(cacheEntity.MallID), cacheEntity, ts);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<UserCenterSetting_CE> GetAsync(long mallId)
        {
            var res = await CacheBase.GetAsync<UserCenterSetting_CE>(UserCenterSetting_CE.GetKey(mallId));
            return res;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public UserCenterSetting_CE Get(long mallId)
        {
            var res = CacheBase.Get<UserCenterSetting_CE>(UserCenterSetting_CE.GetKey(mallId));
            return res;
        }

    }
}
