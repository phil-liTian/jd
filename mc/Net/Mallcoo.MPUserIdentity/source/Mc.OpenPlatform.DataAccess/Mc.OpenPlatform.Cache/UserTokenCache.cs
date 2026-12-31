using Mc.OpenPlatform.CacheEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Cache
{
    public class UserTokenCache
    {
        private CacheBase CacheBase;

        public UserTokenCache()
        {
            CacheBase = new CacheBase();
        }

        /// <summary>
        /// 通过Token获取用户信息
        /// </summary>
        /// <param name="token">Token</param>
        /// <returns></returns>
        public Task<UserToken_CE> GetAsync(string token)
        {
            return CacheBase.GetAsync<UserToken_CE>(UserToken_CE.GetKey(token));
        }
    }
}
