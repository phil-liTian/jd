using Mallcoo.Core.CacheService;
using Mallcoo.Lib.Enum;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business
{
    /// <summary>
    /// 用户token
    /// </summary>
    public class UserTokenBusiness
    {
        public static UserTokenRepo userTokenRepo = new UserTokenRepo();
        
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="userToken"></param>
        /// <returns></returns>
        public async Task AddToken(UserToken userToken)
        {
            await userTokenRepo.Add(userToken);
        }

        
    }
}
