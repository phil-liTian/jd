using Mc.OpenPlatform.Cache;
using Mc.OpenPlatform.CacheEntity;
using Mc.OpenPlatform.Entity.LappUser;
using Mc.OpenPlatform.Repository;
using Mc.OpenPlatform.Repository.LappUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Business.LappUser
{
    /// <summary>
    /// 用户令牌
    /// </summary>
    public class UserTokenBiz
    {
        private static UserTokenCache utCache = new UserTokenCache();

        /// <summary>
        /// 通过Token获取用户令牌信息
        /// </summary>
        /// <param name="token">Token</param>
        /// <returns></returns>
        public Task<UserToken_CE> GetByToken(string token)
        {
            return utCache.GetAsync(token);
        }
    }
}
