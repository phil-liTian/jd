using Raven.CacheClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Cache
{
    /// <summary>
    /// 动态会员码与会员卡号Cache
    /// </summary>
    public class BlackUserCache
    {
        private CacheBase CacheBase;

        #region Instance

        private static Lazy<BlackUserCache> _instance = new Lazy<BlackUserCache>(() => new BlackUserCache());
        public static BlackUserCache Instance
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
        private BlackUserCache()
        {
            CacheBase = new CacheBase();
        }

        /// <summary>
        /// 为mallid+openid设置黑名单缓存
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="openId"></param>
        /// <param name="value"></param>
        /// <returns></returns>
      
        public Task<bool> SetAsync(long mallID, string openId,string value)
        {
            if (string.IsNullOrEmpty(openId))
            {
                return Task.FromResult(false);
            }

            var ts = TimeSpan.FromMinutes(1);

            var key = "bu_" + mallID + "_" + openId;

            return CacheBase.SetAsync<string>(key, value, ts);
        }

       
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dynamicMemberNo"></param>
        /// <returns></returns>
        public async Task<string> GetAsync(long mallID, string openId)
        {
            if (string.IsNullOrEmpty(openId))
            {
                return null;
            }

            var key = "bu_" + mallID + "_" + openId;

            return await CacheBase.GetAsync<string>(key);
        }

    }
}
