using Raven.CacheClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Cache
{
    /// <summary>
    /// MallConfigCache
    /// </summary>
    public class MallConfigCache
    {
        private CacheBase CacheBase;

        #region Instance

        private static Lazy<MallConfigCache> _instance = new Lazy<MallConfigCache>(() => new MallConfigCache());
        public static MallConfigCache Instance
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
        private MallConfigCache()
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
      
        public Task<bool> SetAsync(long mallID, string field,string value)
        {
            if (string.IsNullOrEmpty(field))
            {
                return Task.FromResult(false);
            }

            var ts = TimeSpan.FromMinutes(1);

            var key = "mallconfig_" + mallID + "_" + field;

            return CacheBase.SetAsync<string>(key, value, ts);
        }

       
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dynamicMemberNo"></param>
        /// <returns></returns>
        public async Task<string> GetAsync(long mallID, string field)
        {
            if (string.IsNullOrEmpty(field))
            {
                return null;
            }

            var key = "mallconfig_" + mallID + "_" + field;

            return await CacheBase.GetAsync<string>(key);
        }

    }
}
