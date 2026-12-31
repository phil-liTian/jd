using Mc.ClientUser.CacheEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Cache
{
    /// <summary>
    /// 用户信息缓存
    /// </summary>
    public class UserCache
    {
        private CacheBase CacheBase;

        public UserCache()
        {
            CacheBase = new CacheBase();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public Task<User_CE> GetAsync(long uid)
        {
            if (uid <= 0)
                return Task.FromResult(default(User_CE));
            return CacheBase.GetAsync<User_CE>(User_CE.GetKey(uid));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheEntity"></param>
        /// <returns></returns>
        public Task<bool> SetAsync(User_CE cacheEntity)
        {
            if (cacheEntity == null || cacheEntity.ID <= 0)
                return Task.FromResult(false);
            return CacheBase.SetAsync<User_CE>(User_CE.GetKey(cacheEntity.ID), cacheEntity);
        }
    }
}
