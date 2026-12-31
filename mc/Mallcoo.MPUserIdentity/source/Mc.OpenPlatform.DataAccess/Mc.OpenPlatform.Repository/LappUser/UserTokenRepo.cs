using Mc.OpenPlatform.Entity.LappUser;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Repository.LappUser
{
    /// <summary>
    /// 用户令牌
    /// </summary>
    public class UserTokenRepo : BaseRepository_SP_Mall_Mongo<UserToken, string>
    {
        /// <summary>
        /// 通过Token获取用户令牌信息
        /// </summary>
        /// <param name="token">Token</param>
        /// <returns></returns>
        public UserToken GetByToken(string token)
        {
            return base.Get(p => p.Token == token);
        }
    }
}
