using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using ShoppingMall.Repository;
using Mallcoo.Lib.Entity;
using Mall.Entity;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 用户Token
    /// </summary>
    public class UserTokenRepository : MallBaseRepository_Mongo<UserToken, string>
    {
        /// <summary>
        /// 根据Token获取用户身份信息
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public UserToken GetByToken(string token, int projectType)
        {
            return base.Get(x => x.Token == token && (int)x.Type == projectType);
        }
    }
}
