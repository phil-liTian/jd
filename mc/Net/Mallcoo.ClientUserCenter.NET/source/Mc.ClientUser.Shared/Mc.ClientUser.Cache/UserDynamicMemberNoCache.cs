using Mc.CacheEntity;
using Raven.CacheClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Cache
{
    /// <summary>
    /// 动态会员码与用户Cache
    /// </summary>
    public class UserDynamicMemberNoCache
    {
        private CacheBase CacheBase;

        #region Instance

        private static Lazy<UserDynamicMemberNoCache> _instance = new Lazy<UserDynamicMemberNoCache>(() => new UserDynamicMemberNoCache());
        public static UserDynamicMemberNoCache Instance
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
        private UserDynamicMemberNoCache()
        {
            CacheBase = new CacheBase();
            CacheBase.ConnectionMultiplexer.PreserveAsyncOrder = false;
        }

        private static string UserDynamicMemberNoGetKey(long userID)
        {
            return string.Format("{0}{1}", Mc.CacheEntity.Util.UserDynamicMemberNo, userID);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userID"></param>
        /// <returns></returns>
        public bool Remove(long userID)
        {
            return CacheBase.Remove(UserDynamicMemberNoGetKey(userID));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userID"></param>
        /// <returns></returns>
        public Task<bool> RemoveAsync(long userID)
        {
            return CacheBase.RemoveAsync(UserDynamicMemberNoGetKey(userID));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="dynamicMemberNo"></param>
        /// <returns></returns>
        public Task<bool> SetAsync(long userID,string dynamicMemberNo)
        {
            var ts = TimeSpan.FromSeconds(10);
            return CacheBase.SetAsync<string>(UserDynamicMemberNoGetKey(userID), dynamicMemberNo, ts);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="dynamicMemberNo"></param>
        /// <returns></returns>
        public bool Set(long userID, string dynamicMemberNo)
        {
            var ts = TimeSpan.FromSeconds(10);
            return CacheBase.Set<string>(UserDynamicMemberNoGetKey(userID), dynamicMemberNo, ts);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<string> GetAsync(long userID)
        {
            return await CacheBase.GetAsync<string>(UserDynamicMemberNoGetKey(userID));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userID"></param>
        /// <returns></returns>
        public string Get(long userID)
        {
            return CacheBase.Get<string>(UserDynamicMemberNoGetKey(userID));
        }
    }
}
